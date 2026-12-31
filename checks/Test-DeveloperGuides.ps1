#requires -Version 7.4
# 資料の例を実行せず、ZIPも展開せずに、公開ファイルとの対応を確認する。
# Read-only checks. Run Verify-CreatorKit.ps1 separately for the official signature.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$guide = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root 'CompanionSDK.md')
$readme = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root 'README.md')

# The repository and the signed ZIP can contain different revisions of a guide.
# Check the working copy only against its own inventory.
$inventory = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root 'file-manifest.json') | ConvertFrom-Json
$paths = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($entry in $inventory.files) {
    $relative = [string]$entry.path
    if (!$relative -or $relative -match '(^/|:|\\|(^|/)\.\.?(/|$))' -or !$paths.Add($relative)) {
        throw "Invalid or duplicate repository entry: $relative"
    }
    $file = Get-Item -LiteralPath (Join-Path $root $relative)
    if ($file.Length -ne $entry.bytes -or (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash -cne $entry.sha256) {
        throw "Repository inventory mismatch: $relative"
    }
}
if (!$paths.Contains('README.md')) { throw 'Repository inventory missing README.md' }
"PASS: $($paths.Count) repository inventory entries."

function Assert-GuideText([string]$source, [string]$expected) {
    if (-not $source.Contains($expected)) { throw "Missing reference: $expected" }
}

function Get-CheckedArchive([string]$relative, [string]$page) {
    Assert-GuideText $page $relative
    $archive = Join-Path $root $relative
    $checksum = (Get-Content -LiteralPath "$archive.sha256" -Raw).Trim() -split '\s+\*?', 2
    if ($checksum[1] -cne [IO.Path]::GetFileName($archive) -or
        $checksum[0] -ne (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash) {
        throw "Archive checksum mismatch: $relative"
    }
    return $archive
}

$sdk = Get-CheckedArchive 'downloads/DesktopGadget-4.1.0-CompanionSDK-win-x64.zip' $guide
$kit = Get-CheckedArchive 'downloads/rev2/DesktopGadget-4.0.0-CreatorKit-win-x64.zip' $readme
$hash = (Get-FileHash -LiteralPath $sdk -Algorithm SHA256).Hash
Assert-GuideText $guide $hash
$archive = [IO.Compression.ZipFile]::OpenRead($sdk)
try {
    foreach ($path in 'Creator/ReadingSample.csproj', 'Creator/Program.cs', 'Creator/build.json',
               'Runtime/DesktopGadget.Connect.dll', 'Runtime/library.json', 'Runtime/registration-public.der',
               'Sdk/DesktopGadget.Connect.Sdk.exe') {
        if (!$archive.GetEntry($path)) { throw "Missing SDK component: $path" }
    }
    $reader = [IO.StreamReader]::new($archive.GetEntry('Creator/build.json').Open())
    try { $build = $reader.ReadToEnd() | ConvertFrom-Json } finally { $reader.Dispose() }
    Assert-GuideText $guide $build.Executable.Replace('/', '\')
    Assert-GuideText $guide $build.Operations[0].OperationId
    if ($build.LibraryVersion -ne '4.1.0' -or $build.Library -cne 'release/DesktopGadget.Connect.dll') {
        throw 'Review the production DLL instructions'
    }
} finally { $archive.Dispose() }

$archive = [IO.Compression.ZipFile]::OpenRead($kit)
try {
    foreach ($path in 'Connect/Sample/Operations.cs', 'Connect/Tool/DesktopGadget.Connect.TestHost.exe',
               'samples/hello/HelloPlugin.cs', 'file-manifest.json') {
        if (!$archive.GetEntry($path)) { throw "Missing Creator Kit component: $path" }
    }
} finally { $archive.Dispose() }

foreach ($lang in 'ja', 'en') {
    $page = "docs/$lang/start.md"
    $intro = Get-Content -Raw -Encoding UTF8 -LiteralPath (Join-Path $root $page)
    foreach ($id in 'use', 'lab', 'gadget') {
        Assert-GuideText $readme "$page#$id"
        Assert-GuideText $intro ('<a id="' + $id + '">')
    }
    Assert-GuideText $readme "CompanionSDK.md#$lang"
    Assert-GuideText $intro "CompanionSDK.md#$lang"
    Assert-GuideText $guide ('<a id="' + $lang + '">')
    $steps = if ($lang -eq 'ja') { 'アプリ登録', '承認して登録', '開き直します', '接続中', '再実行の前に' }
             else { 'Register app', 'Approve and register', 'reopen it', 'Connected', 'before trying again' }
    foreach ($step in $steps) { Assert-GuideText $intro $step }
}

$blocks = [regex]::Matches($guide, '(?ms)^```powershell\r?\n(.*?)^```')
if ($blocks.Count -ne 2) { throw 'Expected ZIP and SDK examples' }
foreach ($block in $blocks) {
    $errors = $null
    $null = [Management.Automation.Language.Parser]::ParseInput($block.Groups[1].Value, [ref]$null, [ref]$errors)
    if ($errors) { throw $errors }
}
Assert-GuideText $blocks[0].Groups[1].Value $hash
$example = $blocks[1].Groups[1].Value
$calls = [regex]::Matches($example, '(?m)^ +(?:\$\w+ = )?(?:& \$tool|dotnet) (\S+).*\n(.*)')
if (($calls.ForEach({ $_.Groups[1].Value }) -join ' ') -cne '--list-sdks list issue history publish sign request') {
    throw 'Review the authoring sequence'
}
foreach ($call in $calls) {
    if ($call.Groups[2].Value -notmatch 'if \(\$LASTEXITCODE -ne 0.*throw') {
        throw "Missing stop on failure after $($call.Groups[1].Value)"
    }
}
'PASS: both ZIP hashes, sample paths, JA/EN entry points, PowerShell syntax and exit checks.'
