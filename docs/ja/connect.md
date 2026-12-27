# コンパニオン連携仕様と最初の試験　4.0.0

[目次](../../README.md) · [English](../en/connect.md) · [ひな形の手順](../../Connect/README.md) · [作者向けツール](../../Connect/AuthorGuide.md)

## 最初に確認すること

開発中のアプリは ConnectLab に接続します。Windows 11 x64、.NET 10 SDK と .NET 10 Desktop Runtime を用意してください。本体、実データ、作者鍵は不要です。テストツールは本体の代役で、音声やアバターを呼び出しません。

公式サイト配布版 4.0.0 で EXE を指定して登録できるのは、公式の許可証を持つ OnsenDownload、DownloadSpliter、RadioOrganizer です。これらのアプリは同梱していません。独自の AppID や作者署名だけでは本体に接続できません。Store版にはコネクトがありません。

| 場所 | 役割 |
|---|---|
| [Connect/Sample](../../Connect/Sample/Program.cs) | カウントアプリのソース。まずこのプロジェクトをビルドします。 |
| Connect/Tool | 試験ホスト、試験用 DesktopGadget.Connect.dll、Testing.dll、APIのXML説明。 |
| Connect/Author | 作者が AppID の発行、署名、履歴の管理に使う CLI。アプリの配布物から除外します。 |
| Connect/Runtime | 公式3アプリで使う製品用 DesktopGadget.Connect.dll と DLL 署名情報 library.json。接続許可証は含みません。Tool や Author の DLL と入れ替えないでください。 |
| [Connect/Reference](../../Connect/Reference/Operations.cs) | 操作、引数、結果の型と [試験アプリの実装](../../Connect/Reference/SampleApplication.cs)。 |

## 1. 手元でカウントする

[署名を確認](verify.md)した ZIP を新しいフォルダーに展開し、展開先のルートで PowerShell を開きます。次の例は新規の試験用プロフィールを一つ作ります。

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

両方の画面が開いたら、アプリ側で「このアプリでテスト実行を許可」をオンにし、ツールで「カウント」を選びます。実行時間を 5 秒にして「入力を検査」→「実行」の順に押します。20 段階の進捗と正常終了を確認します。許可を外したときは開始回数が増えないことも確認します。

同じプロフィールで再起動するときは、上の最後の2行だけを同じ名前で実行します。ビルドを変更したら両方を終了し、新しい試験プロフィールでやり直してください。試験登録は Windows ユーザーごとの %LOCALAPPDATA%\DesktopGadget\ConnectLab に保存されます。鍵、履歴、登録情報は第三者に渡さないでください。

## 2. 自作アプリに組み込む

1. [プロジェクト](../../Connect/Sample/DesktopGadget.Connect.Template.csproj)と同じ2つの試験用 DLL を参照します。アドオン用の Product.Sdk.dll は別の仕組みです。サンプル固有の AppID を使い回さず、製品ごとに発行します。
2. [Program.cs](../../Connect/Sample/Program.cs)のように初回に Connect.CreateProfileId() を呼び、アプリがプロフィール別に保存・再読込みします。複数起動では AppID が共通でも ProfileID は別です。PID は再起動で変わります。
3. [Operations.cs](../../Connect/Sample/Operations.cs)の OperationDefinition と処理を対で定義します。sample.count は版1、必須の数値 seconds は1～10秒です。sample.outcome は「正常終了」と「失敗」を試します。入力の型、範囲、候補をアプリ側でも確認します。
4. LabRegistration.PrepareAsync で試験用に登録し、Open でアプリを開きます。Client.StartAsync で非同期に接続します。UIで同期待ちせず、接続できなくてもローカル操作を続けます。終了時は DisposeAsync で解放します。
5. [TemplateWindow.cs](../../Connect/Sample/TemplateWindow.cs)のように、手動と通信の入口で同じ排他制御を使います。変更操作ではアプリで毎回確認し、拒否時は処理を始めません。

## 3. 実行中の取り決め

| やり取り | 判断 |
|---|---|
| StateGet / StateSnapshot | Busy は処理中の状態です。無応答と区別します。 |
| OperationDescribe / OperationCheck | 操作の定義と入力の可否を照会します。入力検査では開始しません。 |
| RunStart / RunSnapshot | 一回の実行に一つの ExecutionId を使います。要求の受付は完了を意味しません。 |
| RunProgress / RunStatus | 件数や段階を進捗として扱います。通知の間引きがあるので、通知の数を処理件数にしません。 |
| RunCancel / RunResult | 中止受付後も停止の確定を待ちます。Succeeded だけを正常終了とし、Failed・Stopped・結果不明なら後続へ進みません。 |

再接続後は同じ ExecutionId で結果を照会します。RunStart は自動再送しません。進捗100％だけで成功と判定せず、結果を確認できないときは保留します。ツールを途中で再起動する試験や同一アプリの複数起動は[ひな形の手順](../../Connect/README.md)を参照してください。

