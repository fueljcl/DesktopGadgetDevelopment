# DesktopGadget ConnectLab　連携アプリのひな形（開発用）

[連携仕様](../docs/ja/connect.md) · [English instructions](../docs/en/connect.md)

Windows x64 と .NET 10 SDK を使用します。ローカルのテストツールと、外部サービスを使わないカウントアプリのソースを収録しています。DesktopGadget 本体の起動や実データの準備は不要です。

## 進捗率・作業の段階・件数を伝える

カウント例は `SampleOperation.WithProgress` で20回の処理の進捗率と実測件数を渡します。従来の `SampleOperation` では引き続き進捗率だけを渡せます。段階があるアプリでは、対応する通信相手に次のように報告できます。

```csharp
await progress(new SampleProgress(60, "analyze", new ProgressCount(1200, 2000)));
// 実際にダウンロードを開始した時点で報告します。
await progress(new SampleProgress(0, "download"));
```

このコールバックは通信の完了を待ちません。DLL は同じ実行で送信待ちの古い値を最新値に置き換えます。件数が不明なら Count を省略します。ファイル名や URL を段階 ID として送らないでください。旧版の相手には未対応の項目を送らず、進捗率だけを使ってください。

## 本店と支店を試す

ZIP を展開し、README.md のあるフォルダーで PowerShell を開きます。初回と再ビルド後、試験証明書の期限切れ時は両アプリとツールを閉じて準備します。

```powershell
dotnet build .\Sample -c Release
$tool = (Resolve-Path .\Tool\DesktopGadget.Connect.TestHost.exe).Path
$app = (Resolve-Path .\Sample\bin\Release\net10.0-windows\DesktopGadget.Connect.Template.exe).Path
foreach ($name in 'sample-main','sample-branch') {
    & $app $name --prepare $tool | Out-Null
    if ($LASTEXITCODE) { throw "登録できませんでした $name" }
}
& $tool sample-main sample-branch
& $app sample-main
& $app sample-branch
```

1. 本店と支店で同じ AppID、異なる ProfileID と PID が表示されることをツールで確認します。
2. 本店だけで「このアプリでテスト実行を許可」をオンにします。本店のタブで「カウント」を選び、実行時間に 10 を入力して「入力を検査」「実行」を押します。
3. 進捗が表示されたらツールだけを閉じ、アプリはそのままにして `& $tool` で起動します。両方のタブが戻り、本店は同じ実行の結果を照会します。本店の開始は1回、支店は0回のままです。支店でも許可して「終了のテスト」で失敗の扱いを確認できます。

## 本体に接続する前の確認

1. 同じアプリの複数プロセスにはそれぞれ異なる ProfileID を割り当て、再起動時に同じ値を読み戻します。PID は現在のプロセスを見分けるときだけ使います。
2. 画面の実行ボタンと通信からの実行は、アプリ側の同じ排他処理を通します。確認を拒否したときは処理を開始せず、拒否を結果として返します。
3. 結果を返す前に通信を切って試します。再接続時は同じ実行 ID の結果を照会し、結果が分からない間は保留します。後続の手順に進めるのは、前の手順の正常終了を確認できた場合だけです。
4. 公式サイト配布版 4.0.0 のコンパニオン登録は公式の対応3アプリ専用です。自作アプリはこのテストツールで検証してください。テストツールの成功だけで本体の許可は得られません。

## 自作アプリへ組み込むとき

- `Sample/Program.cs` でプロフィールごとの初回登録と再読込み、`Operations.cs` で操作・入力条件・進捗報告、`TemplateWindow.cs` で画面との連携や手動操作との排他を確認できます。`Smoke.cs` は開発用の自動検査です。
- ひな形の固定 AppID はこの例専用です。自作アプリでは専用の AppID を使用してください。この試験用登録では本体へ接続できません。
- 登録、前回のタブ、保護された直近の実行記録は Windows ユーザーごとの `%LOCALAPPDATA%\DesktopGadget\ConnectLab` に保存されます。登録情報や鍵は配布しないでください。明示的なタブの追加・削除は次回の一覧にも反映されます。
- 再接続時に開始操作を自動再送しません。アプリまで終了した場合は同じ実行の照合ができないため、未確定の結果を保留します。進捗100％や待機中の表示だけで成功とは判定しません。

## 作者向けツール

AppID の発行、作者署名、発行履歴の管理は [作者向け手順](AuthorGuide.md) を参照してください。参照用ソースは Reference にあります。秘密鍵と登録票は含みません。
