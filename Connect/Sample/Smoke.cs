using DesktopGadget.Connect.Protocol;
using DesktopGadget.Connect.Testing;

namespace DesktopGadget.Connect.Template;

internal static class Smoke
{
    internal static int RunOffline(string name)
    {
        if (!Guid.TryParseExact(name, "N", out _)) return 2;
        ApplicationConfiguration.Initialize();
        using var window = new TemplateWindow(name) { Opacity = 0, ShowInTaskbar = false };
        int result = 1;
        window.Shown += async (_, _) =>
        {
            await Task.Delay(750);
            if (window.TryLocalOperation()) result = 0;
            window.Close();
        };
        Application.Run(window);
        return result;
    }

    internal static async Task<int> RunAsync(string name)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        if (!Guid.TryParseExact(name, "N", out _)) return 2;
        var gate = new ExecutionGate();
        var leases = new IDisposable?[64];
        Parallel.For(0, leases.Length, i => leases[i] = gate.TryEnter());
        var winner = leases.Single(lease => lease != null)!;
        winner.Dispose();
        using (var again = gate.TryEnter() ?? throw new Exception("Gate not released"))
        {
            winner.Dispose();
            if (!gate.IsBusy || gate.TryEnter() != null) throw new Exception("Stale release");
        }
        if (gate.IsBusy) throw new Exception("Gate still occupied");
        await using var app = Program.Open(name);
        app.Client.ConnectionStateChanged += s => Console.WriteLine($"Client {s.Phase} {s.Block} {s.LastEnd}");
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(40));
        await app.Client.StartAsync();
        while (app.Client.Current == null) await Task.Delay(50, timeout.Token);
        var session = app.Client.Current;
        if (app.Starts != 0 || (await session.RequestAsync(new StateGet("host.ready"))).Response
            is not StateSnapshot { Sample.Value: StateValue.Ready }) return 3;
        while ((await session.RequestAsync(new StateGet("host.ready"))).Response is not Rejected { Reason: ReasonCode.Denied })
            await Task.Delay(100, timeout.Token);
        if (app.Starts != 0) return 4;
        app.AllowStart = true;
        if ((await session.RequestAsync(new StateGet("host.ready"))).Response is not Rejected) return 5;
        while (app.Starts < 3 || app.Latest?.State != RunState.Failed || app.Client.Current != null)
            await Task.Delay(50, timeout.Token);
        Console.WriteLine($"Starts {app.Starts}");
        return app.Starts == 3 ? 0 : 6;
    }
}
