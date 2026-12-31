# Try Connect or make a gadget

[Developer downloads](../../README.md#en) · [日本語](../ja/start.md) · [Existing app](#use) · [Local test](#lab) · [Gadgets](#gadget)

To add production support to your own app, use the [Companion SDK 4.1.0 walkthrough](../../CompanionSDK.md#en). A local test needs neither AppID issuance nor a review request.

<a id="use"></a>
## Use an existing companion

1. Install the [website edition of DesktopGadget](https://desktopgadget.org/en/download/#companion) and get a supported release of the companion from its publisher. The Microsoft Store edition lacks Connect.
2. Extract the entire ZIP into the folder where you plan to keep the app. In [Connect](https://desktopgadget.org/en/start/#connect), choose **Manage apps** → **Register app** and select the companion’s EXE. Review the publisher, location and actions before selecting **Approve and register**. Registration alone starts no work.
3. Open the companion. If it’s already running, finish your work and reopen it. In **Manage apps**, check that it shows **Connected** and review the available actions.
4. Give permission for each action you want to run. If the companion asks you to confirm, check what will change before you agree. If the connection drops, check the companion’s log and results before trying again.

**When the registered app lists the action you want, setup is complete.** You can skip the developer downloads, author keys and issuing tools.

If registration fails, check that the EXE, DLL and permit came from the same release. If you replaced only the DLL, extract a fresh copy of the full package from its publisher. A test registration cannot be transferred to DesktopGadget.

<a id="lab"></a>
## Run a local counting test

**You’ll need** Windows 11 x64, the .NET 10 SDK, .NET 10 Desktop Runtime and [Creator Kit 4.0.0 revision 2](../../README.md#downloads). You can leave DesktopGadget, real data and creator registration out of this test.

1. [Verify the revision 2 signature](verify.md) and extract the ZIP into a new folder. Open PowerShell in the folder containing `Connect`.
2. Run the commands in [1. Count to twenty](connect.md#1-count-to-twenty) to open the sample app and test host. Stop if the build or test registration fails.
3. In the app, enable **このアプリでテスト実行を許可** (allow test runs). In the host, select **カウント** (count), set the duration to five seconds, then select **入力を検査** (check input) and **実行** (run).
4. **Look for a successful result after 20 steps.** Turn off permission and try again. The start count should stay the same. Check the final result even if progress reached 100%.

| Problem | What to check |
|---|---|
| `Connect\Sample` or `Connect\Tool` is missing | Both folders belong to Creator Kit. If you see `Creator`, `Runtime` and `Sdk` together, you have the production Companion SDK. |
| The two windows open but the count won’t start | Use the same test profile for both windows, check permission in the app and set a duration of 1–10 seconds. |
| You rebuilt the sample | Close both windows and prepare a fresh test profile. Keep the local registration under `%LOCALAPPDATA%\DesktopGadget\ConnectLab` out of your distribution. |

See [the counting code](../../Connect/Sample/Operations.cs) for progress and item counts. When you’re ready to build your app, start with the [4.1.0 production template](../../CompanionSDK.md#en). Leave the test DLLs and fixed sample AppID in ConnectLab.

<a id="gadget"></a>
## Make a desktop gadget

1. **Try drawing.** Open **For creators → Try a sample → Edit a sample**. Change a shape’s color and apply the edit. Check that the preview reflects the new color. You can do this without registering or installing an SDK.
2. **Try C#.** Follow “Build Hello and run it locally” in [Make your first add-on](getting-started.md). Use the .NET 10 SDK and [HelloPlugin.cs from Creator Kit](../../samples/hello/HelloPlugin.cs). Sign and export the ZIP, then review it in the plugin sandbox. Enter `World` and approve the run. Look for `Hello: World`.

[Six examples](../../samples/README.md) · [Check tools](cli.md) · [Back to developer downloads](../../README.md#en)
