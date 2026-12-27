using System.Collections.Immutable;
using DesktopGadget.Connect.Protocol;

namespace DesktopGadget.Connect.Testing;

public sealed record SampleProgress(int? Percent, string? StageId = null, ProgressCount? Count = null);

public sealed record SampleOperation(OperationDefinition Definition,
    Func<OperationCall, Func<int, Task>, CancellationToken, Task> Run)
{
    private Func<OperationCall, Func<SampleProgress, Task>, CancellationToken, Task>? detailed;

    // Keep the percentage-only entry point for existing applications and offline execution.
    public static SampleOperation WithProgress(OperationDefinition definition,
        Func<OperationCall, Func<SampleProgress, Task>, CancellationToken, Task> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        return new(definition, (call, progress, token) =>
            execute(call, p => p.Percent.HasValue ? progress(p.Percent.Value) : Task.CompletedTask, token))
            { detailed = execute };
    }

    internal Task Execute(OperationCall call, Func<SampleProgress, Task> progress, CancellationToken token) =>
        detailed != null ? detailed(call, progress, token) : Run(call, percent => progress(new(percent)), token);

    // Validate は純粋な入力検査に限る。確認 UI は ConfirmAsync のみで実行する。
    public Func<OperationCall, bool>? Validate { get; init; }
    public Func<OperationCall, CancellationToken, Task<bool>>? ConfirmAsync { get; init; }

    internal void EnsureValid()
    {
        ArgumentNullException.ThrowIfNull(Run);
        if (Definition.Effect == OperationEffect.ChangesData && ConfirmAsync == null)
            throw new ArgumentException("Every change requires local confirmation.");
    }
}

public sealed class SampleApplication : IAsyncDisposable
{
    private sealed class Job(Guid id, bool cancellable, bool confirm)
    {
        internal readonly CancellationTokenSource Stop = new();
        internal RunSnapshot Status = new(id, confirm ? RunState.WaitingForAnswer : RunState.Running, 0, cancellable, false, false);
        internal FinalResult? Result;
        internal long Sequence = 1;
        internal Task Work = Task.CompletedTask;
    }

    private readonly object gate = new();
    public ExecutionGate Executions { get; }
    private long checkedGeneration = -1;
    private readonly LabPair pair;
    private readonly Dictionary<string, SampleOperation> operations;
    private AccessPolicy? access;
    private Job? last;
    private bool allowed;
    private StateValue localState = StateValue.Ready;
    private readonly bool ownsPair;

    // UI から状態を通知する。通信スレッドでは画面を参照せず、最後の値だけを読む。
    public StateValue LocalState
    {
        get { lock (gate) return localState; }
        set
        {
            if (!Enum.IsDefined(value)) throw new ArgumentOutOfRangeException(nameof(value));
            lock (gate)
            {
                localState = value;
                if (value != StateValue.Ready) ClearApproval();
            }
        }
    }

    private void ClearApproval()
    {
        if (access != null && !access.Current.ApprovedStarts.IsEmpty)
            access.Replace(access.Current with { ApprovedStarts = access.Current.ApprovedStarts.Clear() });
    }
    private long revision;
    private int starts;
    public ConnectClient Client { get; }
    public int Starts => Volatile.Read(ref starts);
    public RunSnapshot? Latest { get { lock (gate) return last?.Status; } }

    public bool AllowStart
    {
        get { lock (gate) return allowed; }
        set
        {
            lock (gate)
            {
                allowed = value;
                if (!allowed) ClearApproval();
            }
        }
    }

    public SampleApplication(LabPair pair, string directory, ImmutableArray<SampleOperation> handlers)
        : this(pair, directory, handlers, false) { }

    internal SampleApplication(LabPair pair, string directory, ImmutableArray<SampleOperation> handlers, bool ownsPair, ExecutionGate? executions = null)
    {
        this.pair = pair;
        this.ownsPair = ownsPair;
        Executions = executions ?? new ExecutionGate();
        foreach (var handler in handlers) handler.EnsureValid();
        operations = handlers.ToDictionary(h => h.Definition.OperationId);
        if (ConnectTrust.OperationHash([.. handlers.Select(h => h.Definition)]) != ConnectTrust.OperationHash(pair.Definitions))
            throw new InvalidDataException("Re-register changed operations.");
        Client = new(new(pair.AppId, pair.ProfileId, false, directory, pair.Scope, []),
            (_, role, _) =>
            {
                lock (gate)
                {
                    access = pair.Policy(last?.Status.ExecutionId);
                    return Task.FromResult<ClientTrust?>(role == LabPair.Role ? pair.Client(access) : null);
                }
            }, HandleAsync);
        Client.ConnectionStateChanged += state =>
        {
            if (state.Phase == ConnectionPhase.Connected && state.ConnectionId is { } id)
                _ = Client.ReportAsync(id, new CapabilityChanged());
        };
    }

    private Task<IResponse> HandleAsync(ConnectSession session, ProtocolMessage request, CancellationToken token)
    {
        lock (gate)
        {
            if (session != Client.Current || token.IsCancellationRequested || !session.CanContinue(request))
                return Task.FromResult<IResponse>(new Rejected(ReasonCode.Denied));
            return Task.FromResult(Handle(session, request, access!));
        }
    }

    private IResponse Handle(ConnectSession session, ProtocolMessage message, AccessPolicy policy)
    {
        long generation = Executions.Generation;
        bool busy = (generation & 1) != 0 || last is { Result: null };
        if (message.Body is OperationCheck or RunStart)
        {
            if (!allowed) return new Rejected(ReasonCode.Denied);
            if (busy || localState == StateValue.Busy) return new Rejected(ReasonCode.Busy);
            if (localState != StateValue.Ready) return new Rejected(ReasonCode.Unavailable);
        }
        switch (message.Body)
        {
            case CapabilityList:
                return new Capabilities([new(CapabilityKind.State, "app.ready", 1, true),
                    .. pair.Definitions.Select(d => new Capability(CapabilityKind.Operation, d.OperationId, d.Version, true))]);
            case StateGet { ItemId: "app.ready" }:
                return new StateSnapshot(new("app.ready", busy ? StateValue.Busy : localState,
                    ++revision, DateTimeOffset.UtcNow));
            case OperationDescribe describe:
                return operations[describe.OperationId].Definition;
            case OperationCheck check:
                if (operations[check.Call.OperationId].Validate?.Invoke(check.Call) == false)
                    return new Rejected(ReasonCode.InvalidInput);
                checkedGeneration = generation;
                var ticket = LabPair.Ticket(message.ConnectionId, message.RequestId!.Value);
                policy.Replace(policy.Current with
                {
                    ApprovedStarts = ImmutableDictionary<Guid, OperationCall>.Empty.Add(ticket, check.Call)
                });
                return new OperationReady();
            case RunStart start:
                var operation = operations[start.Call.OperationId];
                if (operation.Validate?.Invoke(start.Call) == false) return new Rejected(ReasonCode.InvalidInput);
                var lease = Executions.TryEnter(checkedGeneration);
                if (lease == null) return new Rejected(Executions.IsBusy ? ReasonCode.Busy : ReasonCode.StateChanged);
                checkedGeneration = -1;
                try
                {
                    policy.Replace(policy.Current with { Executions = [start.ExecutionId] });
                    var jobToStart = new Job(start.ExecutionId, operation.Definition.CanCancel, operation.ConfirmAsync != null);
                    last = jobToStart;
                    jobToStart.Work = Task.Run(() => RunAsync(session, jobToStart, operation, start, lease));
                }
                catch { lease.Dispose(); throw; }
                var job = last;
                return job.Status;
            case RunStatus status when last?.Status.ExecutionId == status.ExecutionId:
                return last.Status;
            case RunResult result when last?.Status.ExecutionId == result.ExecutionId:
                return (IResponse?)last.Result ?? new Rejected(ReasonCode.Pending);
            case RunCancel cancel when last?.Status.ExecutionId == cancel.ExecutionId:
                if (last.Result != null) return new Rejected(ReasonCode.AlreadyFinished);
                return CancelCurrent() ? new Accepted() : new Rejected(ReasonCode.Denied);
            default:
                return new Rejected(ReasonCode.Unsupported);
        }
    }

    // アプリ内の停止ボタン用。手動ジョブの停止権限を通信相手へ渡さない。
    public bool CancelCurrent()
    {
        lock (gate)
        {
            if (last is not { Result: null, Status.CanCancel: true }) return false;
            last.Status = last.Status with { State = RunState.Cancelling, CanCancel = false };
            _ = last.Stop.CancelAsync();
            return true;
        }
    }

    // gate 内で確認する。切断、権限の撤回、別のセッションへの切替えで承認を無効にする。
    private bool StillApproved(ConnectSession session, Guid id) =>
        allowed && localState == StateValue.Ready && session == Client.Current &&
        !session.Closing.IsCompleted && access != null && !access.Revoked.IsCancellationRequested &&
        access.Current.ApprovedStarts.ContainsKey(id);

    private async Task<ReasonCode?> ConfirmAsync(ConnectSession session, Job job, SampleOperation operation, RunStart start)
    {
        if (operation.ConfirmAsync == null) return null;
        using var pending = CancellationTokenSource.CreateLinkedTokenSource(job.Stop.Token);
        pending.CancelAfter(TimeSpan.FromMinutes(1));
        Task<bool>? reply = null;
        try
        {
            reply = operation.ConfirmAsync(start.Call, pending.Token);
            var winner = await Task.WhenAny(reply, session.Closing, session.Completion).WaitAsync(pending.Token);
            if (winner != reply) return ReasonCode.Unavailable;
            if (!await reply) return ReasonCode.Denied;
            pending.Token.ThrowIfCancellationRequested();
            lock (gate)
            {
                if (!StillApproved(session, start.ExecutionId)) return ReasonCode.StateChanged;
                job.Stop.Token.ThrowIfCancellationRequested();
                job.Status = job.Status with { State = RunState.Running };
            }
            return null;
        }
        catch (OperationCanceledException) when (!job.Stop.IsCancellationRequested) { return ReasonCode.Expired; }
        finally
        {
            await pending.CancelAsync();
            // 中止・切断後も、古い確認画面の後始末が終わるまでは次の依頼を受け付けない。
            if (reply != null && !reply.IsCompletedSuccessfully)
            {
                try { await reply; }
                catch (OperationCanceledException) when (pending.IsCancellationRequested) { }
            }
        }
    }

    // 切断しても開始済みの処理を再投入しない。最後の状態だけを同一プロセス内で照会できる。
    private async Task RunAsync(ConnectSession session, Job job, SampleOperation operation, RunStart start, IDisposable lease)
    {
        var id = start.ExecutionId;
        Task Progress(SampleProgress value)
        {
            RunProgress report;
            CancellationToken token;
            lock (gate)
            {
                if (job.Result != null) throw new InvalidOperationException();
                token = job.Stop.Token;
                token.ThrowIfCancellationRequested();
                report = new RunProgress(id, ++job.Sequence, RunState.Running, value.Percent, value.StageId)
                    { Count = value.Count };
                _ = ProtocolMessage.Report(session.ConnectionId, Direction.ApplicationToHost, report);
                job.Status = job.Status with { Percent = report.Percent, StageId = report.StageId, Count = report.Count };
            }
            // Do not wait for the next transmission slot in the application's processing loop.
            _ = session.ReportAsync(report, token);
            return Task.CompletedTask;
        }

        Outcome outcome = Outcome.Succeeded;
        ReasonCode? reason = null;
        try
        {
            reason = await ConfirmAsync(session, job, operation, start);
            job.Stop.Token.ThrowIfCancellationRequested();
            if (reason.HasValue) outcome = Outcome.Failed;
            else
            {
                await session.ReportAsync(new RunStarted(id, 1), job.Stop.Token);
                job.Stop.Token.ThrowIfCancellationRequested();
                lock (gate)
                {
                    if (operation.ConfirmAsync != null && !StillApproved(session, id))
                    {
                        outcome = Outcome.Failed;
                        reason = ReasonCode.StateChanged;
                    }
                    else Interlocked.Increment(ref starts);
                }
                if (reason == null) await operation.Execute(start.Call, Progress, job.Stop.Token);
            }
        }
        catch (OperationCanceledException) when (job.Stop.IsCancellationRequested)
        {
            outcome = Outcome.Stopped;
            reason = ReasonCode.Cancelled;
        }
        catch (Exception)
        {
            outcome = Outcome.Failed;
            reason = ReasonCode.Failed;
        }
        lock (gate)
        {
            job.Result = new(id, ++job.Sequence, outcome, reason);
            var state = outcome switch
            {
                Outcome.Succeeded => RunState.Succeeded,
                Outcome.Stopped => RunState.Stopped,
                _ => RunState.Failed
            };
            job.Status = job.Status with { State = state, CanCancel = false };
            job.Stop.Dispose();
            lease.Dispose();
        }
        await session.ReportAsync(new RunFinished(job.Result));
    }

    public async ValueTask DisposeAsync()
    {
        AllowStart = false;
        await Client.DisposeAsync();
        Task? work;
        lock (gate)
        {
            if (last is { Result: null }) _ = last.Stop.CancelAsync();
            work = last?.Work;
        }
        if (work != null) await work;
        if (ownsPair) pair.Dispose();
    }
}
