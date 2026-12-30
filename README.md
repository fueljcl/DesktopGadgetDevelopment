# DesktopGadget 開発者向けダウンロード / Developer downloads

**[コンパニオンSDK 4.1.0を入手する / Download Companion SDK 4.1.0](CompanionSDK.md)**

公式サイト配布版 4.1.0 向けの製品用連携DLL、AppID発行・署名・申請ツール、サンプルを収録しました。既存アプリは配布元のDLLをお使いください。ガジェット制作と ConnectLab は以下の Creator Kit をお使いください。

For companion apps, use the 4.1.0 SDK with the website edition. It includes the runtime DLL, authoring tools and sample. Keep the original DLL with existing apps. For gadget development and ConnectLab, use Creator Kit below.

## DesktopGadget 4.0.0 Creator Kit · 改訂2 / Revision 2

Windows 11 x64 の DesktopGadget 4.0.0 向けの制作キットです。作品のデータ形式は第1版です。
This Creator Kit targets DesktopGadget 4.0.0 on Windows 11 x64. It uses version-1 add-on formats.

## コンパニオンアプリの開発 / Companion development

[日本語の連携仕様と試験手順](docs/ja/connect.md) · [English integration guide and test procedure](docs/en/connect.md)

Windows 11 x64 と .NET 10 SDK で、同梱のテストツールとカウントアプリを動かせます。4.0.0 本体に登録できるのは公式の対応3アプリです。自作アプリの接続先には ConnectLab を使ってください。Store版にはコネクトはありません。

Build the counting app with the .NET 10 SDK on Windows 11 x64 and connect it to ConnectLab. DesktopGadget 4.0.0 accepts only the three supported official companions. Use the test host for your own app. The Store edition does not include Connect.

### 改訂2 / Revision 2

公式サイト配布版 **4.0.1** で、審査済みの自作アプリを登録できます。開発には **Creator Kit 4.0.0 改訂2** を使います。[ひな形で試験](docs/ja/connect.md)してから、[作者登録・申請・許可証の保存](docs/ja/connect.md#apply)へ進んでください。個人IDでコンパニオン申請用の作者登録ができます。作品の出品・販売には別の手続きが必要です。既存の公式3アプリのDLLは交換しないでください。

The **4.0.1 website edition** accepts reviewed companion apps built with **Creator Kit 4.0.0 revision 2**. [Test your app](docs/en/connect.md), then [register as a creator, submit and save the permit](docs/en/connect.md#apply). You can use your Personal ID to register for companion app submissions. Listing or selling other works requires separate approval. Keep the DLL shipped with each existing official companion.

改訂2の署名済みZIPは4.0.1公開前の資料を含みます。受付状況と申請手順は、このリポジトリの最新版を参照してください。ZIPを検証するときは、ダウンロードしたZIPと同じ版の別添署名を使います。

The signed revision 2 ZIP includes instructions written before 4.0.1 shipped. Use the current guides in this repository for availability and submission steps. Verify the original ZIP with its matching detached signature.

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
