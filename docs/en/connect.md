# Companion integration and first test for 4.0.0

[Contents](../../README.md) · [日本語](../ja/connect.md) · [Sample walkthrough in Japanese](../../Connect/README.md) · [Author commands in Japanese](../../Connect/AuthorGuide.md)

## Connection scope

Use ConnectLab for custom apps on Windows 11 x64 with the .NET 10 SDK and .NET 10 Desktop Runtime. The test host stands in for DesktopGadget. You do not need the main app, real files or a signing key. The host does not trigger speech or avatars.

The website edition of DesktopGadget 4.0.0 accepts only the official, permitted builds of OnsenDownload, DownloadSpliter and RadioOrganizer. These apps are not bundled. An AppID and author signature alone do not enable a third-party app to register. The Store edition does not include Connect.

| Directory | Purpose |
|---|---|
| [Connect/Sample](../../Connect/Sample/Program.cs) | Counting app source. Build this project first. |
| Connect/Tool | Test host, test build of DesktopGadget.Connect.dll, testing helpers and XML API documentation. |
| Connect/Author | Developer CLI for AppID issuance, author signatures and history. Keep it out of your app package. |
| Connect/Runtime | Production DesktopGadget.Connect.dll used by the three official companions, with its library.json signature metadata. No app permits are included. Never swap this DLL with a Tool or Author build. |
| [Connect/Reference](../../Connect/Reference/Operations.cs) | Types for operations, arguments and results, and the [test implementation](../../Connect/Reference/SampleApplication.cs). |

## 1. Count to twenty

[Verify the signed ZIP](verify.md), extract it into a fresh directory and open PowerShell at its root. These commands create a new test profile.

```powershell
Set-Location .\Connect
dotnet build .\Sample -c Release
if ($LASTEXITCODE) { throw "Build failed" }
$tool = (Resolve-Path .\Tool\DesktopGadget.Connect.TestHost.exe).Path
$app = (Resolve-Path .\Sample\bin\Release\net10.0-windows\DesktopGadget.Connect.Template.exe).Path
$name = [guid]::NewGuid().ToString('N')
$p = Start-Process -FilePath $app -ArgumentList $name,'--prepare',('"'+$tool+'"') -Wait -PassThru
if ($p.ExitCode) { throw "Preparation failed" }
Start-Process -FilePath $tool -ArgumentList $name
Start-Process -FilePath $app -ArgumentList $name
```

In the sample app, enable “このアプリでテスト実行を許可” (allow test runs). In the host choose “カウント” (count), set the duration to 5 seconds, then select “入力を検査” (check input) and “実行” (run). Check for a successful result after 20 progress steps. Revoke permission and confirm the start count does not increase on a refused request.

Reuse the last two commands with the same name to reconnect. After rebuilding, close both programs and prepare a fresh test profile. The per-user directory is %LOCALAPPDATA%\DesktopGadget\ConnectLab. Do not share local registrations, keys or history.

## 2. Adapt the sample

1. Reference both test libraries as in the [project file](../../Connect/Sample/DesktopGadget.Connect.Template.csproj). Product.Sdk.dll is for add-ons. Issue your own AppID instead of copying the sample ID.
2. Follow [Program.cs](../../Connect/Sample/Program.cs). Call Connect.CreateProfileId() once per profile. Save and restore this value yourself. Concurrent profiles have distinct IDs and share an AppID. Process IDs change on restart.
3. Pair each OperationDefinition with a handler in [Operations.cs](../../Connect/Sample/Operations.cs). For sample.count version 1, seconds is a required number from 1 to 10. Use sample.outcome to simulate success or failure. Validate arguments and ranges in the app.
4. Register explicitly using LabRegistration.PrepareAsync, then call Open and await Client.StartAsync. Keep the UI responsive and local controls available when offline. Use DisposeAsync on shutdown.
5. Share the same execution gate between local controls and remote requests as in [TemplateWindow.cs](../../Connect/Sample/TemplateWindow.cs). For data changes, confirm each run in the app. A refusal must leave the action unstarted.

## 3. Requests and results

| Exchange | Meaning |
|---|---|
| StateGet / StateSnapshot | Busy is a valid response. It differs from a timeout. |
| OperationDescribe / OperationCheck | Read the operation definition or check inputs without starting work. |
| RunStart / RunSnapshot | Use one ExecutionId per run. Acceptance does not indicate completion. |
| RunProgress / RunStatus | Progress reports may be coalesced. Use counts and stages, not the number of notifications. |
| RunCancel / RunResult | Wait for a final result after cancellation. Only Succeeded permits the next step. Hold on Failed, Stopped or an unknown outcome. |

After reconnecting, query the same ExecutionId instead of replaying RunStart. Even 100% progress is not proof of success. To test reconnection, restart the host during a run. For simultaneous profiles, repeat preparation with another profile name and start the host with both names. Confirm the start count increases only in the selected profile.

## 3. Production template and review request (revision 2)

This prepares for the planned 4.0.1 website edition. DesktopGadget 4.0.0 cannot register custom apps. Public submissions are not open yet. Never replace the DLL in an existing official app.

The [character counter](../../Connect/Creator/Program.cs) works offline. Its text and result stay in the app. Once registration is supported, launch it manually after registration, approve the operation in the host and confirm each run in the app. Automatic launch is excluded.

In the extracted Connect folder, use your verified author GUID, encrypted P-256 PKCS#8 DER author key and initial public key. To export that public key once, run `./Author/DesktopGadget.Connect.Sdk.exe public-key <encrypted-key> <new-public.der>`. Use your own project ID and product name. Skip issue for an existing identity and reuse app.json and the AppID. Stop if any command fails.

```powershell
$tool = '.\Author\DesktopGadget.Connect.Sdk.exe'
$history = Join-Path $env:LOCALAPPDATA 'DesktopGadget\Connect\AuthorHistory'
$author = Read-Host 'Author GUID'
$key = Read-Host 'Encrypted author key path'
$public = Read-Host 'Initial public key path'
$app = & $tool issue $history $author $public example.counter 'My Counter' $key .\Creator\app.json
if ($LASTEXITCODE) { throw 'Issue failed' }
dotnet publish .\Creator\ReadingSample.csproj -c Release -o .\Creator\release
if ($LASTEXITCODE) { throw 'Build failed' }
& $tool sign $history $author $public $app .\Creator\build.json $key .\release.json
if ($LASTEXITCODE) { throw 'Sign failed' }
& $tool request $history $author $public $app .\Creator\build.json .\Runtime\library.json .\request.json
if ($LASTEXITCODE) { throw 'Request failed' }
```

Use [build.json](../../Connect/Creator/build.json) for a single win-x64 EXE (ASCII letters, digits, dots, underscores and hyphens, up to 68 characters including extension), the adjacent runtime DLL and one read-only operation with a custom. prefix. Text inputs need fixed choices. Numbers need both bounds. Pause/resume, writes and external transfers are excluded. Bump the version and sign again after changes.

request.json contains only signed issuance and release records. It grants no access. The issuer must independently check author identity and public keys, review the EXE, DLL and operation, and sign Connect/permit.json. Never submit private keys, passwords, author history or local pairing data.
