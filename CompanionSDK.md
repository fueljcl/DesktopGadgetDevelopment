# DesktopGadget Companion SDK 4.1.0

[ZIP をダウンロード / Download ZIP](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/DesktopGadget-4.1.0-CompanionSDK-win-x64.zip) · [SHA-256](downloads/DesktopGadget-4.1.0-CompanionSDK-win-x64.zip.sha256)

Windows 11 x64 · .NET 10 SDK · [公式サイト配布版 / Website edition](https://desktopgadget.org/download/#companion)

## はじめて作る方へ

1. ZIP の SHA-256 を下記の値と照合し、フォルダーごと展開します。アプリには `Runtime` の DLL を使ってください。`Sdk` は開発ツール用です。
2. [作者IDと鍵の準備](https://desktopgadget.org/start/#author)を済ませ、展開先の `Creator` で下の例を実行します。初回のみ自分の識別名と表示名で AppID を発行します。各コマンドが失敗したら作業を止めてください。継続開発には同じ AppID と発行履歴を使います。
3. [接続申請](https://desktopgadget.org/start/#submit)に `request.json` とビルド済み EXE を提出し、審査後に許可証を保存します。発行履歴、秘密鍵、パスワードは非公開で保管してください。
4. 配布する EXE の隣に署名対象の `DesktopGadget.Connect.dll` と `Connect/permit.json` を配置します。本体でアプリを登録し、必要な操作を個別に承認します。公認一覧に載っても操作の許可は必要です。

既存アプリの DLL だけを交換すると許可証と一致しなくなります。Microsoft Store版にはコネクト機能がありません。[連携仕様とテスト手順](docs/ja/connect.md)も参照してください。Creator Kit 4.0.0 改訂2のテストツールを使う際は、キットごとに別の場所で展開してください。

## Getting started

Check the archive hash and extract the entire ZIP. Use the DLL from `Runtime` for your app. The DLL under `Sdk` is for the CLI. [Register your creator ID and key](https://desktopgadget.org/en/start/#author), then run the example in `Creator`. Issue an AppID only once, using your own names. Stop on any command failure. Keep the same AppID and history for updates. Keep the history, private key and password private.

[Submit](https://desktopgadget.org/en/start/#submit) the EXE and `request.json` for review. Ship the matching DLL and `Connect/permit.json` alongside the EXE. Register the app and approve individual actions even if the app is listed in the signed catalog. Replacing only the DLL invalidates an existing permit. Connect is exclusive to the website edition. See the [integration guide](docs/en/connect.md). Extract Creator Kit separately if using its test host.

## SHA-256

`D01167584BDF34150F5F8B02D91AA88CB80F496415AF364F1042D76821D415FA`

## PowerShell

```powershell
$tool = "..\Sdk\DesktopGadget.Connect.Sdk.exe"
$history = Read-Host "履歴フォルダーの絶対パス"
$author = Read-Host "作者ID（GUID）"
$initial = Read-Host "初回の作者公開鍵ファイル"
$private = Read-Host "暗号化済み作者秘密鍵ファイル"
& $tool issue $history $author $initial sample.reading "Reading Sample" $private app.json
$app = (Get-Content -LiteralPath app.json -Raw -Encoding UTF8 | ConvertFrom-Json).Issue.Record.ApplicationId
dotnet publish ReadingSample.csproj -c Release -o release
& $tool sign $history $author $initial $app build.json $private release.json
& $tool request $history $author $initial $app build.json ..\Runtime\library.json request.json
```
