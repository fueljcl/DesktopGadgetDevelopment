# DesktopGadget 開発者向けダウンロード / Developer downloads

**[日本語](#ja) · [English](#en) · [ダウンロード / Downloads](#downloads)**

<a id="ja"></a>
## 何をしたいですか？

| 目的 | 最初に開くもの | できたことの目安 |
|---|---|---|
| 配布済みのアプリを使う | [コネクトで登録する](docs/ja/start.md#use) · 開発キット不要 | 公式サイト配布版でアプリを登録し、使いたい操作を確認できる |
| 連携を手元で試す | [ConnectLab](docs/ja/start.md#lab) · Creator Kit 4.0.0 改訂2 | 本体や作者鍵を使わずに、5秒のカウントが正常終了する |
| 自分のアプリに連携を組み込み、申請する | [コンパニオンSDK 4.1.0](CompanionSDK.md#ja) · 公式サイト配布版 | ひな形で「こんにちは」が5文字と表示される。その版の申請へ進める |
| ガジェットを作る | [図形の編集と Hello](docs/ja/start.md#gadget) | 最初はSDKなしで色を変えてプレビュー。C#の例では `Hello: World` が表示される |

コネクトは公式サイト配布版の機能です。Microsoft Store版にはありません。既存アプリのDLLは配布元のものを使ってください。

<a id="en"></a>
## What would you like to do?

| Goal | Start here | First result |
|---|---|---|
| Use an existing companion | [Register the app in Connect](docs/en/start.md#use) · No SDK needed | The website edition lists the app and lets you review its actions. |
| Try a local connection | [ConnectLab](docs/en/start.md#lab) · Creator Kit 4.0.0 revision 2 | A five-second count succeeds without DesktopGadget or an author key. |
| Integrate and submit your own app | [Companion SDK 4.1.0](CompanionSDK.md#en) · Website edition | The example shows `5` for `こんにちは`. You can then prepare the build for review. |
| Make a gadget | [Edit a drawing and try Hello](docs/en/start.md#gadget) | Preview a color change without an SDK. The C# example displays `Hello: World`. |

Connect is available in the website edition only. The Microsoft Store edition lacks Connect. Keep the DLL that came with each companion.

<a id="downloads"></a>
## ダウンロード / Download

### DesktopGadget Companion SDK 4.1.0

**[入手・検証・申請 / Download, verify and submit](CompanionSDK.md)** · Windows 11 x64 · .NET 10 SDK

製品用のDLL、作者向けCLI、文字数を数えるひな形が入っています。Creator Kitとは別のフォルダーに展開します。

Includes the runtime DLL, developer CLI and character counter. Extract the SDK and Creator Kit into separate folders.

### DesktopGadget 4.0.0 Creator Kit · 改訂2 / Revision 2

ガジェット制作と ConnectLab 用です。Windows 11 x64 向けで、作品のデータ形式は第1版です。下のZIP、同じ改訂の署名、公開鍵、検証スクリプトをそろえ、[署名を確認](docs/ja/verify.md)してから展開してください。

Use this kit for gadget development and ConnectLab on Windows 11 x64. It uses version-1 add-on formats. Save the ZIP, matching revision 2 signature, public key and verification script together. [Verify the signature](docs/en/verify.md) before extracting.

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

[計測・番組表のデータ形式](docs/ja/preview-2.7.md) · [Metrics and programme data](docs/en/preview-2.7.md)

### 版と検証の範囲 / Versions and verification

[4.0の連携仕様](docs/ja/connect.md)とZIP内の手順は、当時の本体やツール向けです。審査済みアプリの登録は公式サイト配布版4.0.1から利用できます。4.1.0の開発と申請には[コンパニオンSDKの手順](CompanionSDK.md#ja)を使います。

The [4.0 integration guide](docs/en/connect.md) and archived instructions describe earlier releases. The website edition added registration of reviewed apps in 4.0.1. For 4.1.0, use the [Companion SDK walkthrough](CompanionSDK.md#en).

Creator KitはダウンロードしたZIP内の `file-manifest.json` と別添署名で検証します。リポジトリ直下の[ファイル一覧](file-manifest.json)は、ここで閲覧できる手順とキットのファイルを照合するためのものです。説明書は配布後も更新しています。[以前の一覧](https://github.com/fueljcl/DesktopGadgetDevelopment/blob/3df9e1305033c561be223360ee3d41f8c3e4f14c/file-manifest.json)も参照できます。

Verify Creator Kit with the inventory **inside the ZIP** and its detached signature. The [repository inventory](file-manifest.json) checks the listed files here, including guides updated since release. The [earlier inventory](https://github.com/fueljcl/DesktopGadgetDevelopment/blob/3df9e1305033c561be223360ee3d41f8c3e4f14c/file-manifest.json) remains available.

[資料の整合性チェック / Check the guides](checks/Test-DeveloperGuides.ps1) · PowerShell 7.4+ · `pwsh -NoProfile -File ./checks/Test-DeveloperGuides.ps1`
