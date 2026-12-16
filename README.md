# DesktopGadget 2.1.0 Creator Kit

Windows 11 x64 の DesktopGadget 2.1.0 向けの制作キットです。作品のデータ形式は第1版です。
This Creator Kit targets DesktopGadget 2.1.0 on Windows 11 x64. It uses version-1 add-on formats.

## ダウンロード / Download

公式署名済みの2.1.0制作キットです。ZIP、別添署名、公開鍵を同じ場所に保存し、検証手順に従ってください。
Download the officially signed 2.1.0 Creator Kit. Save the ZIP, detached signature, and public key together, then follow the verification guide.

- [Creator Kit 2.1.0 ZIP](downloads/DesktopGadget-2.1.0-CreatorKit-win-x64.zip)
- [署名 / Signature](downloads/DesktopGadget-2.1.0-CreatorKit-win-x64.signature.json) · [SHA-256](downloads/DesktopGadget-2.1.0-CreatorKit-win-x64.zip.sha256) · [公開鍵 / Public key](downloads/official-release.pub) · [検証スクリプト / Verification script](downloads/Verify-CreatorKit.ps1)

## ガイド / Guides

| はじめに / Start here | 日本語 | English |
|---|---|---|
| サンプルの編集・最初の作品 / Try a sample and make an add-on | [制作ガイド](docs/ja/getting-started.md) | [Getting started](docs/en/getting-started.md) |
| 本体・必要な環境 / App and prerequisites | [利用ガイド](docs/ja/user-guide.md) | [User guide](docs/en/user-guide.md) |
| 2.1.0の変更点 / What's new in 2.1.0 | [リリースノート](docs/ja/release-notes.md) | [Release notes](docs/en/release-notes.md) |
| 検証範囲 / Compatibility checks | [2.1の確認範囲](docs/ja/compatibility.md) | [2.1 compatibility](docs/en/compatibility.md) |
| データの形式 / Data formats | [仕様](docs/ja/reference.md) | [Reference](docs/en/reference.md) |
| 検査コマンド / Check commands | [検査ツール](docs/ja/cli.md) | [Check tools](docs/en/cli.md) |
| 正式配布物の署名確認 / Verify a signed release | [確認方法](docs/ja/verify.md) | [Verification](docs/en/verify.md) |
| サンプル / Examples | [サンプル一覧](samples/README.md) | [Sample list](samples/README.md) |
| 利用条件 / Terms | [利用案内](docs/ja/usage-ja.md) | [Use of the software](docs/en/usage-en.md) |
| データの取扱い / Data handling | [公式サイトの案内](https://desktopgadget.org/privacy/) | [Official privacy information](https://desktopgadget.org/en/privacy/) |

`tools/` は Creator SDK と検査ツール、`samples/` は改造して試せる6例、`schemas/` は作品の入力形式です。検査ツールの実行には .NET 10 Runtime、アプリ内と外部でのC#コンパイルには .NET SDK 10 が必要です。
`tools/` contains the Creator SDK and validation CLI, `samples/` contains six editable examples, and `schemas/` describes an add-on input format. The CLI requires .NET 10 Runtime. Compiling C# inside or outside the app requires .NET SDK 10.

サンプルとSDKは、正式版2.1.0の一般版と管理版の公開ライブラリーでも動作を確認しました。
The examples and SDK also passed against the public libraries in both formal 2.1.0 editions.

配布ZIPの内容署名の確認手順を上の表から参照できます。同梱ファイルのSHA-256は `file-manifest.json` に記載しています。
The table above links to instructions for verifying the release ZIP's content signature. The `file-manifest.json` inventory lists the files and their SHA-256 hashes.

## DesktopGadget 2.7.0 の変更点 / Changes in DesktopGadget 2.7.0

[製作者向けガイド](docs/ja/preview-2.7.md) では、ネットワーク計測の6項目、未取得とゼロの区別、センサーパックの役割、番組表の CSV 形式を紹介します。配布中の Creator Kit は 2.1.0 です。上記の署名とファイル一覧は、このキットの ZIP に対応します。

The [guide for creators](docs/en/preview-2.7.md) explains six network metrics, how to distinguish missing readings from zero, what Sensor Pack provides and how to format programme listings as CSV. The current Creator Kit is 2.1.0. The signature and file inventory above cover its ZIP file.

[公式サイト / Official website](https://desktopgadget.org/) · [Creator Kit公開リポジトリ / Public Creator Kit repository](https://github.com/fueljcl/DesktopGadgetDevelopment) · [キットの利用条件 / Kit terms](LICENSE.md) · [第三者表記 / Notices](NOTICE.md)
