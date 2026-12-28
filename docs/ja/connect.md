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

## 3. 製品用ひな形と申請資料（改訂2）

公式サイト配布版4.0.1で、審査を通過した版を利用できます。開発と試験には4.0.0改訂2を使います。4.0.0本体とStore版では自作アプリを登録できません。

<a id="apply"></a>
### 作者IDと鍵を用意する

1. 公式サイト配布版で個人IDに接続します。管理画面の「クリエイター向け」→「クリエイター登録・出品」を開き、使うIDを確認して登録を進めます。この登録でコンパニオンアプリの接続を申請できます。作品の出品・販売には別の手続きが必要です。登録できない場合は鍵やIDを作り直さず、[サポート](https://desktopgadget.org/support/)に画面名とエラー表示をお知らせください。
2. 「Creatorの鍵を管理」で作者鍵を準備し、別の場所にバックアップして確認します。「公開鍵を初回登録・登録確認」を済ませます。個人IDへのログイン鍵と作者署名用の鍵は別々に保管します。
3. 「コンパニオンアプリの接続申請」を開いて「Creator Kitで使う作者ID」をコピーします。このGUIDを下の `$author` に使います。個人IDや自分で生成したGUIDは使用できません。別のGUIDで試験した場合は新しい作業用フォルダーにひな形を展開して初回発行からやり直します。

### 製品用の版を作る

[文字数を確認する例](../../Connect/Creator/Program.cs) は未登録でも単独で動作します。文字列や結果は送信しません。連携時はアプリ登録後に通常起動し、本体で操作を個別承認し、実行ごとにアプリでも確認します。自動起動は対象外です。

[作者向け手順](../../Connect/AuthorGuide.md) で作者ID、暗号化した作者鍵、初回公開鍵と履歴の保存先を用意します。次は展開先の Connect フォルダーから実行する新規発行の例です。識別子と製品名は自分のものに変更します。発行済みなら issue は省略し、保存済みの app.json と AppID を使います。各コマンドが失敗したら先に進まないでください。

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

[build.json](../../Connect/Creator/build.json) には win-x64 の単一EXE（英数字と . _ -、拡張子込み68字以内）、同じ場所の製品DLL、custom. で始まる読み取り専用操作1件を指定します。文字列は固定候補、数値は上下限が必須です。一時停止・再開、データ変更、外部送信は対象外です。ビルド内容を変更したときは版を上げて署名し直します。

request.json は署名済みの発行記録と配布版の情報だけを含みます。これだけで接続できません。作者IDと公開鍵の確認、EXE・DLL・操作の審査、発行者による Connect/permit.json の署名が別途必要です。秘密鍵、パスワード、作者履歴、端末の登録情報は渡さないでください。

### 審査に出して利用者に届ける

1. 「新しく申請」で `request.json` と署名した版のEXE（256 MiB以下）を選び、版と対象を確認して送信します。送信中・審査待ち・発行待ちは合計3件までです。
2. 「申請状況を更新」で進み具合を確認します。送信が途切れたら「同じEXEを選んで再開」を選びます。差し戻されたら理由を確認し、EXEを変更した場合は版を上げて再署名・再申請します。
3. 「許可証発行済み」になったら「許可証を保存」を選びます。承認後も発行が終わるまで待ちます。次の3ファイルを同じ配布フォルダーに入れます。

```text
ReadingSample.exe
DesktopGadget.Connect.dll
Connect/permit.json
```

4. 別のテスト用フォルダーに展開し、コネクトの「登録・管理」→「アプリ登録」でEXEを選びます。内容を確認して登録し、アプリを手動起動します。実行許可は操作ごとに確認し、アプリ側で拒否した場合と許可した場合を試してください。申請用JSON、鍵、発行履歴、端末の設定は配布しません。
