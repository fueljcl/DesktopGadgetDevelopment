using System.Collections.Immutable;
using DesktopGadget.Connect.Protocol;
using DesktopGadget.Connect.Testing;

namespace DesktopGadget.Connect.Template;

internal static class Operations
{
    // 開発用の固定値。自作アプリに組み込む際は SDK で発行した AppID に置き換える。
    internal static readonly Guid AppId = new("e9b41038-bdb0-4716-95c6-1b982c919f29");

    internal static readonly ImmutableArray<SampleOperation> All =
    [
        SampleOperation.WithProgress(new("sample.count", 1, "カウント", "指定した秒数だけ進捗を報告します。",
            OperationEffect.ReadOnly, [new("seconds", InputKind.Number, true, "実行時間", [], 1, 10, "秒")],
            true, true, false, false), CountAsync),
        new(new("sample.outcome", 1, "終了のテスト", "選んだ結果で終了します。",
            OperationEffect.ReadOnly, [new("outcome", InputKind.Text, true, "終了方法", ["正常終了", "失敗"])],
            false, false, false, false), TestOutcomeAsync)
    ];

    private static async Task CountAsync(OperationCall call, Func<SampleProgress, Task> progress, CancellationToken stop)
    {
        var duration = TimeSpan.FromSeconds((double)call.Inputs.Single().Number!.Value);
        for (int step = 1; step <= 20; step++)
        {
            await Task.Delay(duration / 20, stop);
            await progress(new(step * 5, Count: new(step, 20)));
        }
    }

    private static Task TestOutcomeAsync(OperationCall call, Func<int, Task> progress, CancellationToken stop)
    {
        if (call.Inputs.Single().Text == "失敗") throw new InvalidOperationException();
        return Task.CompletedTask;
    }
}
