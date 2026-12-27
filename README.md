# DesktopGadget 4.0.0 Creator Kit · 改訂2 / Revision 2

Windows 11 x64 の DesktopGadget 4.0.0 向けの制作キットです。作品のデータ形式は第1版です。
This Creator Kit targets DesktopGadget 4.0.0 on Windows 11 x64. It uses version-1 add-on formats.

## コンパニオンアプリの開発 / Companion development

[日本語の連携仕様と試験手順](docs/ja/connect.md) · [English integration guide and test procedure](docs/en/connect.md)

Windows 11 x64 と .NET 10 SDK で、同梱のテストツールとカウントアプリを動かせます。4.0.0 本体に登録できるのは公式の対応3アプリです。自作アプリの接続先には ConnectLab を使ってください。Store版にはコネクトはありません。

Build the counting app with the .NET 10 SDK on Windows 11 x64 and connect it to ConnectLab. DesktopGadget 4.0.0 accepts only the three supported official companions. Use the test host for your own app. The Store edition does not include Connect.

### 改訂2 / Revision 2

自作アプリ向けの製品用ひな形と許可証の申請資料を作る `request` を追加しました。まず [ConnectLabで試験](docs/ja/connect.md) し、次に [製品用ひな形](Connect/Creator/Program.cs) を使います。公式サイト版4.0.1での受け入れを予定しています。現時点では申請の一般受付は開始していません。既存の3アプリのDLLは交換しないでください。

This revision adds a production template and the `request` command for preparing an application for review. Start with [ConnectLab](docs/en/connect.md), then try the [production template](Connect/Creator/Program.cs). Support is planned for the 4.0.1 website edition. Public submissions are not open yet. Do not replace the DLL in existing apps.

## ダウンロード / Download

公式署名済みの4.0.0制作キットです。ZIP、別添署名、公開鍵を同じ場所に保存し、検証手順に従ってください。
Download the officially signed 4.0.0 Creator Kit. Save the ZIP, detached signature, and public key together, then follow the verification guide.

- [Creator Kit 4.0.0 ZIP · 改訂2 / Revision 2](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/rev2/DesktopGadget-4.0.0-CreatorKit-win-x64.zip)
- [署名 / Signature](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/rev2/DesktopGadget-4.0.0-CreatorKit-win-x64.signature.json) · [SHA-256](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/rev2/DesktopGadget-4.0.0-CreatorKit-win-x64.zip.sha256) · [公開鍵 / Public key](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/official-release.pub) · [検証スクリプト / Verification script](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/Verify-CreatorKit.ps1)

[4.0.0 初版の配布物と署名 / Original 4.0.0](https://github.com/fueljcl/DesktopGadgetDevelopment/tree/af90d19ea131056b93719328319567ad883590ac/downloads)

[前版 2.1.0 の配布物と署名 / Previous 2.1.0 release](https://github.com/fueljcl/DesktopGadgetDevelopment/tree/b86f617b5919900acea694f6fce95441dbfd8737/downloads)

## ガイド / Guides

| はじめに / Start here | 日本語 | English |
|---|---|---|
| サンプルの編集・最初の作品 / Try a sample and make an add-on | [制作ガイド](docs/ja/getting-started.md) | [Getting started](docs/en/getting-started.md) |
| 本体・必要な環境 / App and prerequisites | [利用ガイド](docs/ja/user-guide.md) | [User guide](docs/en/user-guide.md) |
| 4.0.0の変更点 / What's new in 4.0.0 | [リリースノート](docs/ja/release-notes.md) | [Release notes](docs/en/release-notes.md) |
| 検証範囲 / Compatibility checks | [4.0の確認範囲](docs/ja/compatibility.md) | [4.0 compatibility](docs/en/compatibility.md) |
| データの形式 / Data formats | [仕様](docs/ja/reference.md) | [Reference](docs/en/reference.md) |
| 検査コマンド / Check commands | [検査ツール](docs/ja/cli.md) | [Check tools](docs/en/cli.md) |
| 正式配布物の署名確認 / Verify a signed release | [確認方法](docs/ja/verify.md) | [Verification](docs/en/verify.md) |
| サンプル / Examples | [サンプル一覧](samples/README.md) | [Sample list](samples/README.md) |
| 利用条件 / Terms | [利用案内](docs/ja/usage-ja.md) | [Use of the software](docs/en/usage-en.md) |
| データの取扱い / Data handling | [公式サイトの案内](https://desktopgadget.org/privacy/) | [Official privacy information](https://desktopgadget.org/en/privacy/) |

`tools/` は Creator SDK と検査ツール、`samples/` は改造して試せる6例、`schemas/` は作品の入力形式です。検査ツールの実行には .NET 10 Runtime、アプリ内と外部でのC#コンパイルには .NET SDK 10 が必要です。
`tools/` contains the Creator SDK and validation CLI, `samples/` contains six editable examples, and `schemas/` describes an add-on input format. The CLI requires .NET 10 Runtime. Compiling C# inside or outside the app requires .NET SDK 10.

配布ZIPの内容署名の確認手順を上の表から参照できます。同梱ファイルのSHA-256は `file-manifest.json` に記載しています。
The table above links to instructions for verifying the release ZIP's content signature. The `file-manifest.json` inventory lists the files and their SHA-256 hashes.


[計測・番組表のデータ形式](docs/ja/preview-2.7.md) · [Metrics and programme data](docs/en/preview-2.7.md)
