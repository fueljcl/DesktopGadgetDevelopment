using DesktopGadget.Connect.Testing;

namespace DesktopGadget.Connect.Template;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        string name = args.FirstOrDefault() ?? "main";
        try
        {
            string directory = LabPair.DirectoryFor(name);
            if (args is [_, "--prepare", var host])
            {
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "profile.id");
                if (!File.Exists(path))
                {
                    using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                    file.Write(Connect.CreateProfileId().ToByteArray());
                }
                Registration(name).PrepareAsync(host).GetAwaiter().GetResult();
                return 0;
            }
            if (args is [_, "--smoke"]) return Smoke.RunAsync(name).GetAwaiter().GetResult();
            if (args is [_, "--offline"]) return Smoke.RunOffline(name);
            if (args.Length > 1) return 2;
            ApplicationConfiguration.Initialize();
            Application.Run(new TemplateWindow(name));
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine(ex.GetType().Name);
            return 1;
        }
    }

    private static LabRegistration Registration(string name) =>
        new(name, Operations.AppId, new Guid(File.ReadAllBytes(Path.Combine(LabPair.DirectoryFor(name), "profile.id"))),
            Operations.All);

    internal static SampleApplication Open(string name, ExecutionGate? executions = null)
    {
        var app = Registration(name).Open(executions);
        app.LocalState = Protocol.StateValue.Ready;
        return app;
    }
}
