using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using DesktopGadget.Connect;
using DesktopGadget.Connect.Identity;
using DesktopGadget.Connect.Protocol;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var window = new Form { Text = "文字数の確認 / Character count", Width = 500, Height = 210 };
        var input = new TextBox { Dock = DockStyle.Top, Text = "こんにちは" };
        var count = new Button { Dock = DockStyle.Top, Text = "確認 / Count", Height = 36 };
        var result = new Label { Dock = DockStyle.Top, Height = 32 };
        var state = new Label { Dock = DockStyle.Bottom, Height = 48, Text = "単独動作 / Offline" };
        window.Controls.AddRange([result, count, input, state]);
        var gate = new CompanionGate();
        void ShowCount() => result.Text = new StringInfo(input.Text).LengthInTextElements.ToString();
        count.Click += (_, _) => { using var lease = gate.TryEnter(); if (lease != null) ShowCount(); };
        using var stop = new CancellationTokenSource();
        window.FormClosing += (_, _) => stop.Cancel();
        Task? worker = null;
        window.Shown += (_, _) => worker = Task.Run(() => ListenAsync(window, gate, state, ShowCount, stop.Token));
        Application.Run(window);
        worker?.GetAwaiter().GetResult();
    }

    private static byte[] Resource(string name)
    {
        using var stream = typeof(Program).Assembly.GetManifestResourceStream("DesktopGadget.Connect." + name)
            ?? throw new InvalidDataException();
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    private static async Task ListenAsync(Form window, CompanionGate gate, Label state, Action show, CancellationToken stop)
    {
        try
        {
            var project = AppDefinition.Decode(Resource("AppDefinition")).Issue.Record.Project;
            var root = CompanionPermit.InstallationDirectory(Application.ExecutablePath, Resource("RegistrationKey"));
            var pointer = Path.Combine(root, "default.txt");
            if (!File.Exists(pointer)) return;
            var profile = Guid.ParseExact((await File.ReadAllTextAsync(pointer, stop)).Trim(), "N");
            var dir = Path.Combine(root, profile.ToString("N"));
            using var owner = File.Open(Path.Combine(dir, "owner.lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            var pfx = ProtectedData.Unprotect(await File.ReadAllBytesAsync(Path.Combine(dir, "identity.bin"), stop),
                null, DataProtectionScope.CurrentUser);
            X509Certificate2 cert;
            try { cert = X509CertificateLoader.LoadPkcs12(pfx, null); }
            finally { CryptographicOperations.ZeroMemory(pfx); }
            using (cert)
            {
                static bool Valid(OperationCall call) => call is { OperationId: "custom.count", Version: 1, Inputs.IsEmpty: true };
                await using var link = await CompanionConnection.OpenAsync(project, dir, profile, cert, gate, Valid,
                    (_, token) => window.InvokeAsync(() => MessageBox.Show(window, "文字数を確認しますか？ / Count characters?",
                        "DesktopGadget", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)
                        == DialogResult.Yes, token),
                    (_, _, token) => window.InvokeAsync(() => { token.ThrowIfCancellationRequested(); show(); }, token), stop);
                await window.InvokeAsync(() => { state.Text = "連携待機 / Listening"; }, stop);
                await Task.Delay(Timeout.Infinite, stop);
            }
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
        catch (Exception)
        {
            if (!stop.IsCancellationRequested)
                window.BeginInvoke(() => state.Text = "単独動作。登録を確認してください。 / Offline. Check registration.");
        }
    }
}
