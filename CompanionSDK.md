# DesktopGadget Companion SDK 4.1.0

[ZIP をダウンロード / Download ZIP](https://github.com/fueljcl/DesktopGadgetDevelopment/raw/refs/heads/main/downloads/DesktopGadget-4.1.0-CompanionSDK-win-x64.zip) · [SHA-256](downloads/DesktopGadget-4.1.0-CompanionSDK-win-x64.zip.sha256)

[開発者向けダウンロード](README.md#ja) · [Developer downloads](README.md#en) · [日本語](#ja) · [English](#en) · [PowerShell](#powershell) · [再開 / Resume](#retry) · [配布 / Package](#package)

<a id="ja"></a>
## はじめて作る方へ

このSDKは、Windows 11 x64で自分のアプリを公式サイト配布版4.1.0に連携させるためのものです。[既存アプリの登録](docs/ja/start.md#use)や[作者鍵を使わない手元の試験](docs/ja/start.md#lab)なら、そちらの手順だけで始められます。Microsoft Store版にはコネクトがありません。

### 1. ひな形と作者情報を準備する

1. .NET 10 SDKを用意します。[SHA-256](#sha-256)が一致したZIPを新しいフォルダーに展開します。`Creator` が作業場所です。製品用の `DesktopGadget.Connect.dll` と署名情報 `library.json` は `Runtime` にあります。`Sdk` のDLLはツール専用です。
2. 公式サイト配布版で[作者登録と鍵の準備](https://desktopgadget.org/start/#author)を済ませ、バックアップと公開鍵の登録を確認します。「コンパニオンアプリの接続申請」の「Creator Kitで使う作者ID」をコピーします。これが `Registered author GUID` です。個人IDやアプリのAppIDとは別です。作品の出品・販売には別の手続きがあります。
3. 作者の履歴フォルダー、**初回**の作者公開鍵、現在の暗号化済み作者鍵のファイルを用意します。初めて履歴を作る方は、展開先や配布先の外に専用のフォルダーを用意してください。初回の公開鍵をまだ保存していない場合は、下の[鍵と履歴の確認](#retry)を参照します。パスワードはツールが求めたときだけ入力します。

### 2. 初回と継続開発を選ぶ

| 状況 | [PowerShell](#powershell)で選ぶもの |
|---|---|
| この製品のAppIDを発行したことがない | `NEW`。ほかのPCやバックアップにも発行履歴がないことを確認します。個人情報を含まない固有の識別名（半角英数字と `.` `_` `-`）と製品名を入力し、初回だけ `ISSUE` と入力します。発行後の `app.json` と履歴を保管します。 |
| 発行済み、再ビルド、更新、発行後のエラー | `UPDATE`。同じ作者の履歴、初回公開鍵、元の `app.json` を使います。見つからなければ[復旧を優先](#retry)します。新しいAppIDは発行しません。 |

この例は同梱の `ReadingSample.csproj` 用です。`app.json` はビルドに必要です。継続時は元の `app.json` を `Creator` に置きます。前回の `release` フォルダー、`release.json`、`request.json` があればその版の記録として別に保管します。署名済みの内容を変更するときは `build.json` のアプリの `Version` を上げます。`LibraryVersion` は `4.1.0` です。

<a id="test-ja"></a>
### 3. 画面で確かめて申請する

1. [コマンド](#powershell)が最後まで通ったら `release\ReadingSample.exe` を手動で起動します。単独動作のまま「こんにちは」で「確認 / Count」を押し、**5** と表示されれば成功です。文字列と結果はアプリ内に留まります。
2. 自作アプリでは `Creator/Program.cs` の `custom.count` と `build.json` の `Operations` を見比べ、操作ID、版、入力条件と実際の動作をそろえます。ひな形は入力引数のない読み取り専用操作です。変更後は同じAppIDでビルドと署名をやり直します。
3. [接続申請](https://desktopgadget.org/start/#submit)の「新しく申請」で `request.json` とその版のEXEを選びます。公開項目に個人情報や秘密を入れません。申請状況を確認し、許可証が発行されたら「許可証を保存」を選びます。
4. [配布構成](#package)を確認してから、新しいフォルダーで[登録と操作の確認](docs/ja/start.md#use)を試します。公認一覧への掲載後も、操作ごとに許可を確認します。

<a id="en"></a>
## Getting started

Use this SDK on Windows 11 x64 to integrate your own app with the 4.1.0 website edition. For an existing app, [register the publisher’s build](docs/en/start.md#use). For a local test without author keys, [try ConnectLab](docs/en/start.md#lab). The Microsoft Store edition lacks Connect.

### 1. Prepare the template and author files

1. Install the .NET 10 SDK. [Check the ZIP hash](#sha-256) and extract the entire archive into a fresh folder. Work in `Creator`. The production `DesktopGadget.Connect.dll` and its `library.json` are in `Runtime`. The DLL in `Sdk` is for the CLI only.
2. [Register as a creator and prepare your key](https://desktopgadget.org/en/start/#author) in the website edition. Verify your backup and public key registration. In **Companion app submissions**, copy **Author GUID for Creator Kit**. Enter that value at `Registered author GUID`. Your Personal ID and your app’s AppID serve different purposes. Listing or selling works requires separate approval.
3. Locate your author history folder, **initial** author public key and current encrypted author key. For your first author history, prepare a private folder outside the SDK and distribution folders. If you haven’t saved the initial public key yet, see [keys and history](#retry). Enter your password only when the tool prompts for it.

### 2. Choose your workflow

| Situation | Choose in [PowerShell](#powershell) |
|---|---|
| This product has never had an AppID | `NEW`. Check history on all development PCs and backups first. Use only letters A–Z, a–z, digits, `.`, `_` and `-` for the permanent project identifier. Leave personal details out of both the identifier and product name, then type `ISSUE` once. Keep `app.json` and the history. |
| Existing AppID, rebuild, update or error after issuance | `UPDATE`. Reuse the same author history, initial public key and original `app.json`. [Recover missing files](#retry) before continuing. Never issue a replacement AppID. |

The example targets the included `ReadingSample.csproj`. It requires `app.json` to build. For an update, put the original `app.json` in `Creator`. Preserve earlier versions of the `release` folder, `release.json` and `request.json` elsewhere. If the signed contents change, increment the app’s `Version` in `build.json`. Keep `LibraryVersion` at `4.1.0`.

<a id="test-en"></a>
### 3. Test and submit

1. After the [commands](#powershell) succeed, open `release\ReadingSample.exe` manually. In **Offline** mode, leave the default text `こんにちは` and press **Count**. Look for **5**. Both the text and count stay in the app.
2. Compare `custom.count` in `Creator/Program.cs` with `Operations` in `build.json`. Keep the operation ID, version, inputs and implementation in sync as you adapt the sample. The example is read-only with no arguments. After editing, rebuild and sign with the same AppID.
3. In [Companion app submissions](https://desktopgadget.org/en/start/#submit), choose **New submission** and select `request.json` and the EXE from that exact build. Keep secrets and personal details out of public fields. Check the status and choose **Save permit** once the permit has been issued.
4. Check the [package layout](#package), then [register and test](docs/en/start.md#use) a fresh copy. Review each operation even if the app appears in the signed catalog.

## SHA-256

`D01167584BDF34150F5F8B02D91AA88CB80F496415AF364F1042D76821D415FA`

ZIPの保存先で次の確認を行います。値が違えば展開しません。

Run this check in the download folder. If the hash differs, stop before extracting.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $file = '.\DesktopGadget-4.1.0-CompanionSDK-win-x64.zip'
    $expected = 'D01167584BDF34150F5F8B02D91AA88CB80F496415AF364F1042D76821D415FA'
    if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $expected) {
        throw 'Companion SDK ZIP hash mismatch'
    }
    'SHA-256 OK'
}
```

## PowerShell

**作業場所は4.1.0の `Creator` です。** コード全体をまとめて実行します。途中から実行せず、停止した場合は[再開手順](#retry)を確認します。

**Run the whole block from `Creator` in the 4.1.0 SDK.** If it stops, see [how to resume](#retry) before trying again.

```powershell
& {
    $ErrorActionPreference = 'Stop'
    $tool = (Get-Item -LiteralPath '..\Sdk\DesktopGadget.Connect.Sdk.exe').FullName
    foreach ($file in 'ReadingSample.csproj', 'build.json', '..\Runtime\library.json',
                       '..\Runtime\DesktopGadget.Connect.dll', '..\Runtime\registration-public.der') {
        if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing $file" }
    }
    $build = Get-Content -LiteralPath build.json -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($build.LibraryVersion -ne '4.1.0') { throw 'Check SDK and LibraryVersion' }
    foreach ($path in 'release', 'release.json', 'request.json') {
        if (Test-Path -LiteralPath $path) { throw "Keep previous outputs separately: $path" }
    }

    $sdks = dotnet --list-sdks
    if ($LASTEXITCODE -ne 0 -or -not ($sdks -match '^10\.0\.')) { throw 'Check the .NET 10 SDK' }

    $mode = Read-Host 'NEW (never issued) / UPDATE (existing AppID)'
    if ($mode -cnotin 'NEW', 'UPDATE') { throw 'Choose NEW or UPDATE' }
    $hasApp = Test-Path -LiteralPath app.json -PathType Leaf
    if ($mode -ceq 'UPDATE' -and -not $hasApp) { throw 'Recover app.json from history' }
    if ($mode -ceq 'NEW' -and (Test-Path -LiteralPath app.json)) { throw 'Check existing AppID' }

    $history = Read-Host 'Author history folder (full path)'
    $author = [guid]::Parse((Read-Host 'Registered author GUID'))
    $initial = Read-Host 'Initial author public key file (full path)'
    $key = Read-Host 'Encrypted author key file (full path)'
    if ($author -eq [guid]::Empty -or -not (Test-Path -LiteralPath $history -PathType Container)) {
        throw 'Check the author and history folder'
    }
    foreach ($path in $initial, $key) {
        if (-not (Test-Path -LiteralPath $path -PathType Leaf)) { throw 'Check key files' }
    }

    if ($mode -ceq 'NEW') {
        if (Get-ChildItem -LiteralPath $history -Force) {
            & $tool list $history $author $initial
            if ($LASTEXITCODE -ne 0) { throw 'Check author history' }
        }
        $project = Read-Host 'Your permanent project identifier'
        $name = Read-Host 'Your product name'
        if (-not $project -or -not $name) { throw 'Enter both names' }
        if ((Read-Host 'No existing AppID for this product? Type ISSUE') -cne 'ISSUE') {
            throw 'Issuance cancelled'
        }
        & $tool issue $history $author $initial $project $name $key app.json
        if ($LASTEXITCODE -ne 0) { throw 'Check history before retrying' }
    }

    $definition = Get-Content -LiteralPath app.json -Raw -Encoding UTF8 | ConvertFrom-Json
    $app = [guid]::Parse($definition.Issue.Record.ApplicationId)
    if ($app -eq [guid]::Empty) { throw 'Invalid AppID' }
    & $tool history $history $author $initial $app
    if ($LASTEXITCODE -ne 0) { throw 'Check the original AppID and history' }

    dotnet publish ReadingSample.csproj -c Release -o release
    if ($LASTEXITCODE -ne 0) { throw 'Publish failed' }
    $runtime = (Get-FileHash -LiteralPath '..\Runtime\DesktopGadget.Connect.dll').Hash
    if ((Get-FileHash -LiteralPath 'release\DesktopGadget.Connect.dll').Hash -ne $runtime) {
        throw 'Published DLL does not match Runtime'
    }
    & $tool sign $history $author $initial $app build.json $key release.json
    if ($LASTEXITCODE -ne 0) { throw 'Signing failed' }
    & $tool request $history $author $initial $app build.json ..\Runtime\library.json request.json
    if ($LASTEXITCODE -ne 0) { throw 'Request creation failed' }
    'Ready for local testing: release\ReadingSample.exe'
}
```

**[成功したら「5」を確認して申請へ](#test-ja) · [After success, check for 5 and submit](#test-en)**

<a id="retry"></a>
## 途中で止まったら / If something stops

| 状況 / Situation | 再開する前に / Before resuming |
|---|---|
| 発行を試したが `app.json` がない / Missing definition after issuance | 同じ履歴で `list` を確認し、記録があれば `export` で元の定義を新しいファイルに書き出します。履歴がない場合はバックアップを確認します。 / Use `list` on the original history, then `export` the existing definition to a fresh file. If history is missing, check your backups. |
| ビルド・署名で停止 / Publish or signing failed | 以前の出力は申請に使いません。元の `app.json` と履歴を保ち、原因を直して `UPDATE` を選びます。 / Keep the original definition and history. Fix the error, preserve old outputs separately and use `UPDATE`. Keep stale files out of the submission. |
| 署名後に `request` だけ失敗 / Only `request` failed | 署名時のEXE、DLL、`build.json` を保管します。`Runtime/library.json` と出力先を確認し、同じ版の `request` 引数を `--help` で確認します。 / Preserve the signed build and `build.json`. Check `Runtime/library.json`, the output path and the `request` arguments for that build in `--help`. |
| 申請の送信が中断 / Upload interrupted | 「同じEXEを選んで再開」で申請時と同じファイルを使います。 / Choose **Resume with the same EXE** and select the original build. |
| DLLと許可証が一致しない / DLL or permit mismatch | 許可証が発行された版の一式を使います。 / Use all files from the release covered by the permit. |

`Creator` で `..\Sdk\DesktopGadget.Connect.Sdk.exe --help` を実行すると、`list`、`export`、`public-key` の引数を確認できます。初回の公開鍵は、初回登録した暗号化済み作者鍵から `public-key` で書き出せます。鍵を更新済みの場合は、保存しておいた初回の公開鍵を使います。履歴と発行記録を確認できるまで `NEW` を使わないでください。

From `Creator`, see `..\Sdk\DesktopGadget.Connect.Sdk.exe --help` for `list`, `export` and `public-key` arguments. Use `public-key` to export the initial public key from the original encrypted author key. After rotating keys, keep using the saved initial public key for history checks. Stop if you cannot establish which AppID belongs to your product.

<a id="package"></a>
## 配布するファイル / Files to ship

```text
ReadingSample.exe
DesktopGadget.Connect.dll
Connect/permit.json
```

許可証が発行されたEXE、署名時のDLL、保存した許可証を組み合わせます。申請用JSON、秘密鍵、パスワード、作者履歴、端末の登録情報は配布しません。

Ship the reviewed EXE, the exact DLL used for signing and the issued permit together. Keep submission files, private keys, passwords, author history and local registrations out of the package.

[開発者向けダウンロードに戻る](README.md#ja) · [Back to developer downloads](README.md#en)
