using DesktopGadget.Connect.Protocol;
using DesktopGadget.Connect.Testing;

namespace DesktopGadget.Connect.Template;

internal sealed class TemplateWindow : Form
{
    private readonly Label state = new() { AutoSize = true, Text = "接続を準備中" };
    private readonly Label run = new() { AutoSize = true, Text = "開始 0 回" };
    private readonly Label reply = new() { AutoSize = true };
    private readonly Button ask = new() { Text = "模擬状態を照会", AutoSize = true, Enabled = false };
    private readonly Button toggle = new() { Text = "接続を休止", AutoSize = true, Enabled = false };
    private readonly CheckBox permit = new() { Text = "このアプリでテスト実行を許可", AutoSize = true, Enabled = false };
    private readonly ProgressBar progress = new() { Width = 440, Height = 14 };
    private readonly System.Windows.Forms.Timer refresh = new() { Interval = 120 };
    private SampleApplication? app;
    private bool closing;
    private int local;
    private readonly ExecutionGate executions = new();
    private readonly Button manual = new() { Text = "手動カウント（5秒）", AutoSize = true };
    private readonly Button stop = new() { Text = "中止", AutoSize = true, Enabled = false };
    private CancellationTokenSource? manualStop;
    private Task? manualWork;
    private readonly Button independent = new() { AutoSize = true, Text = "単独操作   0 回", Margin = new Padding(3, 16, 3, 3) };
    internal bool TryLocalOperation()
    {
        independent.PerformClick();
        return local == 1 && app?.Starts == 0 && app.Client.State.Phase == ConnectionPhase.Waiting;
    }

    internal TemplateWindow(string name)
    {
        Text = "連携アプリのひな形   •   " + name;
        Font = new Font("Yu Gothic UI", 10);
        ClientSize = new Size(510, 410);
        MinimumSize = Size;
        BackColor = Color.White;
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(21),
            FlowDirection = FlowDirection.TopDown, WrapContents = false };
        Controls.Add(panel);
        independent.Click += (_, _) => independent.Text = $"単独操作   {++local} 回";
        var actions = new FlowLayoutPanel { AutoSize = true };
        actions.Controls.AddRange([ask, toggle]);
        var localActions = new FlowLayoutPanel { AutoSize = true };
        localActions.Controls.AddRange([manual, stop]);
        manual.Click += async (_, _) =>
        {
            var lease = executions.TryEnter();
            if (lease == null) return;
            manualWork = CountAsync(lease);
            await manualWork;
        };
        stop.Click += (_, _) =>
        {
            if (manualStop != null) manualStop.Cancel();
            else app?.CancelCurrent();
        };
        panel.Controls.AddRange([new Label { Text = "SDK 接続   /   " + name, AutoSize = true,
            Font = new Font(Font.FontFamily, 15, FontStyle.Bold), ForeColor = Color.Teal },
            state, permit, actions, reply, run, progress, localActions, independent]);
        permit.CheckedChanged += (_, _) => { if (app != null) app.AllowStart = permit.Checked; };
        ask.Click += async (_, _) =>
        {
            if (app?.Client.Current is not { } session) return;
            var result = await session.RequestAsync(new StateGet("host.ready"));
            reply.Text = result.Response switch
            {
                StateSnapshot s => $"模擬応答   {s.Sample.Value}",
                Rejected r => $"模擬拒否   {r.Reason}",
                _ => result.Status.ToString()
            };
        };
        toggle.Click += async (_, _) =>
        {
            if (app == null) return;
            if (app.Client.State.Phase is ConnectionPhase.Paused or ConnectionPhase.Blocked)
                await app.Client.ResumeAsync();
            else await app.Client.DisconnectAsync();
        };
        refresh.Tick += (_, _) => RefreshStatus();
        Shown += async (_, _) =>
        {
            try
            {
                app = Program.Open(name, executions);
                permit.Enabled = toggle.Enabled = true;
                refresh.Start();
                await app.Client.StartAsync();
            }
            catch (Exception ex)
            {
                refresh.Start();
                state.Text = $"単独動作中   SDK で再登録してください ({ex.GetType().Name})";
            }
        };
        FormClosing += async (_, e) =>
        {
            if (closing) { e.Cancel = true; return; }
            if (app == null && manualWork == null) return;
            e.Cancel = true;
            closing = true;
            Enabled = false;
            refresh.Dispose();
            manualStop?.Cancel();
            if (manualWork != null) await manualWork;
            manualWork = null;
            if (app != null) await app.DisposeAsync();
            app = null;
            closing = false;
            BeginInvoke(Close);
        };
    }

    private async Task CountAsync(IDisposable lease)
    {
        using (lease)
        using (var cancel = new CancellationTokenSource())
        {
            manualStop = cancel;
            RefreshStatus();
            try
            {
                await Operations.All[0].Run(new("sample.count", 1, [new("seconds", Number: 5)]),
                    percent => { progress.Value = percent; return Task.CompletedTask; }, cancel.Token);
            }
            catch (OperationCanceledException) when (cancel.IsCancellationRequested) { }
            finally { manualStop = null; }
        }
    }

    private void RefreshStatus()
    {
        manual.Enabled = !executions.IsBusy;
        stop.Enabled = manualStop != null || app?.Latest?.CanCancel == true;
        if (manualStop != null) run.Text = "手動カウント実行中";
        if (app == null || manualStop != null) return;
        var connection = app.Client.State;
        string phase = connection.Phase switch
        {
            ConnectionPhase.Connected => "接続中",
            ConnectionPhase.Waiting => "接続待ち",
            ConnectionPhase.Paused => "休止中",
            ConnectionPhase.Blocked => "接続保留",
            _ => "未接続"
        };
        state.Text = $"PID {Environment.ProcessId}   •   {phase}   {connection.Block} {connection.LastEnd}";
        toggle.Text = connection.Phase is ConnectionPhase.Paused or ConnectionPhase.Blocked ? "接続を再開" : "接続を休止";
        ask.Enabled = app.Client.Current != null;
        var status = app.Latest;
        string outcome = status?.State switch
        {
            RunState.Running => "実行中",
            RunState.Cancelling => "中止処理中",
            RunState.Stopped => "中止",
            RunState.Failed => "失敗",
            RunState.Succeeded => "完了",
            _ => "待機中"
        };
        run.Text = $"開始 {app.Starts} 回     {outcome}";
        progress.Value = status?.Percent ?? 0;
    }
}
