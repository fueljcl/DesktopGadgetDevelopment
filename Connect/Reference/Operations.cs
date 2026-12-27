using System.Collections.Immutable;

namespace DesktopGadget.Connect.Protocol;

/// <summary>操作条件の型。</summary>
public enum InputKind
{
    /// <summary>対象日</summary>
    Date,
    /// <summary>数値</summary>
    Number,
    /// <summary>真偽値</summary>
    Boolean,
    /// <summary>短い文字列</summary>
    Text,
}

/// <summary>操作の影響。変更は登録済みの対象と操作を限定し、アプリ側で毎回確認します。</summary>
public enum OperationEffect
{
    /// <summary>未確認</summary>
    Unknown,
    /// <summary>ローカル読取専用</summary>
    ReadOnly,
    /// <summary>データ変更</summary>
    ChangesData,
    /// <summary>外部送信</summary>
    ExternalTransfer,
}

/// <summary>入力項目の定義。固定候補は文字列用、上下限と単位は数値用です。</summary>
public sealed record InputDefinition(string Id, InputKind Kind, bool Required, string Description,
    ImmutableArray<string> Choices, decimal? Minimum = null, decimal? Maximum = null, string? Unit = null);

/// <summary>一つの入力条件。定義の型に対応する値を一つだけ指定します。</summary>
public sealed record Argument(string Id, DateOnly? Date = null, decimal? Number = null,
    bool? Boolean = null, string? Text = null);

/// <summary>版と入力を確定した操作。対象プロフィールは接続で決まります。</summary>
public sealed record OperationCall(string OperationId, int Version, ImmutableArray<Argument> Inputs);

/// <summary>指定した操作の定義を問い合わせます。</summary>
public sealed record OperationDescribe(string OperationId) : IRequest<OperationDefinition>;

/// <summary>操作の定義と対応機能。表示用の説明を実行命令に変換しません。</summary>
public sealed record OperationDefinition(string OperationId, int Version, string Name, string Description,
    OperationEffect Effect, ImmutableArray<InputDefinition> Inputs, bool SupportsProgress,
    bool CanCancel, bool CanPause, bool CanResume) : IResponse
{
    /// <summary>操作 ID・版・入力の整合性を検査します。権限や実行可否は別途確認してください。</summary>
    public bool Accepts(OperationCall call) => Validation.Accepts(this, call);
}

/// <summary>指定した条件での受付可否を確認します。予約も業務開始も行いません。</summary>
public sealed record OperationCheck(OperationCall Call) : IRequest<OperationReady>;

/// <summary>確認時点で受付可能です。</summary>
public sealed record OperationReady : IResponse
{
    /// <summary>受付確認を行った双方が同じ接続・要求から一回分の実行 ID を得ます。権限は別途照合します。</summary>
    public static Guid ExecutionId(Guid connectionId, Guid checkRequestId)
    {
        if (connectionId == Guid.Empty || checkRequestId == Guid.Empty) throw new ArgumentException();
        return new(System.Security.Cryptography.SHA256.HashData(
            [.. connectionId.ToByteArray(), .. checkRequestId.ToByteArray()]).AsSpan(0, 16));
    }
}

/// <summary>一回の実行の状態。</summary>
public enum RunState
{
    /// <summary>受付済み</summary>
    Accepted,
    /// <summary>実行中</summary>
    Running,
    /// <summary>回答待ち</summary>
    WaitingForAnswer,
    /// <summary>一時停止中</summary>
    Paused,
    /// <summary>中止処理中</summary>
    Cancelling,
    /// <summary>成功</summary>
    Succeeded,
    /// <summary>失敗</summary>
    Failed,
    /// <summary>停止確定</summary>
    Stopped,
    /// <summary>結果不明</summary>
    OutcomeUnknown,
}

/// <summary>確定した結果だけを表します。</summary>
public enum Outcome
{
    /// <summary>成功</summary>
    Succeeded,
    /// <summary>失敗</summary>
    Failed,
    /// <summary>停止確定</summary>
    Stopped,
}

/// <summary>本体が発行した実行 ID で一度の処理を依頼します。要求 ID とは独立です。</summary>
public sealed record RunStart(Guid ExecutionId, OperationCall Call) : IRequest<RunSnapshot>;

/// <summary>指定した実行の現在状態を照会します。</summary>
public sealed record RunStatus(Guid ExecutionId) : IRequest<RunSnapshot>;

/// <summary>受付時または照会時の状態。進捗不明なら Percent は null です。</summary>
public sealed record RunSnapshot(Guid ExecutionId, RunState State, int? Percent,
    bool CanCancel, bool CanPause, bool CanResume) : IResponse
{
    /// <summary>判明している作業段階の識別子。</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? StageId { get; init; }
    /// <summary>実測した処理件数。件数を公表しない場合は省略します。</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ProgressCount? Count { get; init; }
}

/// <summary>同一段階での処理済み件数と総件数。</summary>
public sealed record ProgressCount(long Completed, long Total);

/// <summary>確定結果を再照会します。未完了・記録なし・期限切れは拒否理由で区別します。</summary>
public sealed record RunResult(Guid ExecutionId) : IRequest<FinalResult>;

/// <summary>確定結果と最終報告番号。成果物や業務データを格納する欄はありません。</summary>
public sealed record FinalResult(Guid ExecutionId, long Sequence, Outcome Outcome, ReasonCode? Reason) : IResponse;

/// <summary>指定した実行の協調中止を依頼します。</summary>
public sealed record RunCancel(Guid ExecutionId) : IRequest<Accepted>;

/// <summary>実行中の処理の一時停止を依頼します。</summary>
public sealed record RunPause(Guid ExecutionId) : IRequest<Accepted>;

/// <summary>同じ実行の再開を依頼します。</summary>
public sealed record RunResume(Guid ExecutionId) : IRequest<Accepted>;

/// <summary>アプリ内で登録した画面だけを表示します。</summary>
public sealed record ViewOpen(string ViewId) : IRequest<Accepted>;

/// <summary>最終報告が本体に記録されたか確認します。</summary>
public sealed record RunReceipt(Guid ExecutionId, long Sequence) : IRequest<ReceiptStatus>;

/// <summary>最終報告の記録有無。未確認でも再実行しません。</summary>
public sealed record ReceiptStatus(bool Recorded) : IResponse;

/// <summary>業務の実開始。報告番号は実行ごとに1以上で単調に増やします。</summary>
public sealed record RunStarted(Guid ExecutionId, long Sequence) : IReport;

/// <summary>進捗と現在の段階。100%でも完了報告を別に送ります。</summary>
public sealed record RunProgress(Guid ExecutionId, long Sequence, RunState State, int? Percent,
    string? StageId = null) : IReport
{
    /// <summary>実測した処理件数。件数を公表しない場合は省略します。</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public ProgressCount? Count { get; init; }
}

/// <summary>実行の最終報告。再照会時と同じ確定結果を使います。</summary>
public sealed record RunFinished(FinalResult Result) : IReport;
