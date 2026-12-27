# AppID の発行・作者署名と履歴

[連携仕様](../docs/ja/connect.md) · [English guide](../docs/en/connect.md)

この手順は作者の開発環境用です。作者署名はアプリの発行元と版を示します。4.0.0 で一般の自作アプリを本体に登録する権限は付与しません。連携試験は [ConnectLab](README.md) を使います。作業ディレクトリはこの Connect フォルダーです。

## 準備

Windows の PowerShell で `.`（ZIP 内の Connect フォルダー）を作業ディレクトリにする。作者 ID は既に確認した GUID を使う。署名には既存の作者鍵作成機能で用意した ECDSA P-256 の暗号化 PKCS#8（PBES2、DER）を使用する。パスワードはコマンドを実行してから非表示で入力する。引数や環境変数には指定しない。

```powershell
$tool = '.\Author\DesktopGadget.Connect.Sdk.exe'
$history = Join-Path $env:LOCALAPPDATA 'DesktopGadget\Connect\AuthorHistory'
$author = Read-Host '作者ID（GUID）'
$key = Read-Host '暗号化した作者鍵のパス'
$public = '.\creator.public.der'
& $tool public-key $key $public
```

`public-key` は公開鍵を新規保存し、照合用の指紋を表示する。既に初回の公開鍵がある場合はそのファイルを使う。履歴を移すときは、元の開発環境で確認した初回公開鍵と指紋を別途照合する。作者 ID と鍵の対応をこのツールから公式登録する機能はない。

## 製品を新規登録する

```powershell
& $tool list $history $author $public
$app = & $tool issue $history $author $public shop.sales '店舗集計' $key .\app.json
& $tool history $history $author $public $app
```

`shop.sales` は製品名を変えても維持するプロジェクト識別子。半角英数字と `.`、`_`、`-` を使い、個人情報やパスを含めない。製品を派生させる場合は別の識別子と名称で新規発行する。同じ作者の同一履歴内で同じ識別子・製品名の再試行は同じ初回記録を返す。別の識別子で現在の製品名が重複した場合は、既存 ID を表示して中断する。

履歴を先に確定し、初回発行の署名済み定義 `app.json` を新規保存する。これをプロジェクトで保管する。プロフィールごとの `ProfileId` はアプリ側で別途保存する。履歴の保存後に定義の出力が失敗したら、表示された AppID か `list` の結果を使って `export` する。履歴が見つからないときは発行前にバックアップを確認する。

## ビルド後に配布版を署名する

`build.json` の例。ファイルパスはこの JSON の場所を基準に解決する。起動アセンブリを分離していない場合は `EntryAssembly` に `null` を指定する。公開操作は [OperationDefinition](Reference/Operations.cs) の配列で宣言する。

```json
{
  "Version": "1.0.0",
  "Target": "win-x64",
  "Executable": "release/Shop.exe",
  "EntryAssembly": null,
  "Library": "release/DesktopGadget.Connect.dll",
  "LibraryVersion": "4.0.0",
  "Operations": [
    {
      "OperationId": "custom.aggregate", "Version": 1, "Name": "売上集計",
      "Description": "店舗の売上を集計する", "Effect": "ReadOnly",
      "Inputs": [], "SupportsProgress": true, "CanCancel": true,
      "CanPause": false, "CanResume": false
    }
  ]
}
```

```powershell
& $tool sign $history $author $public $app .\build.json $key .\release.json
& $tool export $history $author $public $app .\app-copy.json
& $tool export $history $author $public $app .\release-copy.json 1.0.0 win-x64
```

配布版には初回の署名済み定義と指定版の署名を含める。ファイル名と SHA-256、版、対象構成、操作定義が対象になる。絶対パスは含めない。同一の版・構成で同じ内容を再出力する場合は元の署名を使う。内容や署名鍵が変わる場合は新しい版を指定する。作者署名は DLL の公式署名を代替しない。接続時には本体が DLL の公式署名と登録済みの実ファイルを独立して照合する。

## 申請資料の作成（改訂2）

```powershell
& $tool request $history $author $public $app .\build.json .\Runtime\library.json .\request.json
```

署名済みの単一EXEと外付けDLLの組を使います。許可証は別途必要です。[製品用ひな形と手順](../docs/ja/connect.md) を確認してください。

## 製品への接続

4.0.0 の本体用の許可証は、公式の対応アプリを対象に発行者が別に発行します。作者側のテストには不要です。発行者用の鍵、登録票、許可証はいずれも本キットに含みません。テストツールのペア情報を製品に転用しないでください。

## 履歴の照会・更新・引継ぎ

```powershell
& $tool list $history $author $public '店舗' active
& $tool list $history $author $public $app
& $tool rename $history $author $public $app '店舗別集計' $key
& $tool backup $history $author $public .\author-backup.json
```

- `list` は作者単位で現名称・過去の名称の部分一致、AppID、状態（`active`、`retired`、`all`）を検索する。全製品の状態絞り込みには検索語に空文字を渡す。
- `rotate <履歴> <作者ID> <初回公開鍵> <AppID> <現秘密鍵> <次秘密鍵>` で対象製品の鍵を変更する。新旧両方の署名を確認する。以降も履歴検査には初回公開鍵、配布署名には新しい秘密鍵を使う。利用者側の鍵変更承認は別途必要。旧鍵を紛失した場合の強制置換はできない。
- `retire <履歴> <作者ID> <初回公開鍵> <AppID> <現秘密鍵>` は対象 ID を履歴上で廃止する。廃止後は新たな署名や再発行を行わない。既存の利用者環境に対する失効操作は行わない。
- `import <履歴> <作者ID> <初回公開鍵> <バックアップ>` は署名と履歴のつながりを検証し、同じ記録を重複させずに未登録の続きを追加する。分岐や競合は取込み全体を中断する。出力は追加件数。
- `restore <履歴> <作者ID> <初回公開鍵> <app.json>` は初回発行だけを復元する。更新や廃止の記録は復元できない。履歴が残っている場合は `import` を優先する。

履歴は作者ごとにローカルディレクトリで排他制御し、一時ファイルを同期してから置換する。上限は作者ごとに8,192件、JSON は16 MiB。独立した履歴間の発行を一元管理する仕組みはなく、外部に照合先がなければ古い正常なバックアップへの巻戻しや末尾の消失は検出できない。複数 PC では発行前に履歴を同期する。
