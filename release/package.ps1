# Package only the two verified executables and the offline help page. Never copy a bin tree.
[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path $PSScriptRoot '..\outputs'))
$ErrorActionPreference = 'Stop'
$work = (Resolve-Path -LiteralPath "$PSScriptRoot\..").Path
$app = Join-Path $work 'app\bin\Xiaobing.exe'
$upgrade = Join-Path $work 'upgrade\Upgrade.exe'
$version = '10.6.2'
$prefix = "小冰桌宠"
$utf8 = [Text.UTF8Encoding]::new($false)
Add-Type -AssemblyName System.Drawing
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
function Get-ReleaseDigest([string]$Path) {
    (Get-FileHash -Algorithm SHA256 -LiteralPath $Path).Hash
}
function ConvertTo-EmbeddedPng([string]$Path) {
    if ([IO.Path]::GetExtension($Path) -eq '.ico') {
        $icon = [Drawing.Icon]::new($Path,128,128)
        $stream = [IO.MemoryStream]::new()
        try {
            $bitmap = $icon.ToBitmap()
            try { $bitmap.Save($stream, [Drawing.Imaging.ImageFormat]::Png) } finally { $bitmap.Dispose() }
            $bytes = $stream.ToArray()
        } finally { $stream.Dispose(); $icon.Dispose() }
    } else {
        $bytes = [IO.File]::ReadAllBytes($Path)
    }
    if ([BitConverter]::ToString($bytes,0,8) -ne '89-50-4E-47-0D-0A-1A-0A') { throw "Invalid PNG $Path" }
    'data:image/png;base64,' + [Convert]::ToBase64String($bytes)
}
foreach ($exe in @($app,$upgrade)) {
    if ((Get-Item -LiteralPath $exe).VersionInfo.FileVersion -ne "$version.0") { throw "Wrong executable version $exe" }
}
$appHash = Get-ReleaseDigest $app
$upgradeHash = Get-ReleaseDigest $upgrade
$hashField = 'NewHash="' + $appHash + '"'
if (![IO.File]::ReadAllText("$work\upgrade\Payload.g.cs").Contains($hashField)) { throw 'Rebuild the upgrade package for this application.' }
$stub = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($upgrade))
$target = $stub.GetType('Upgrade',$true).GetField('NewHash',[Reflection.BindingFlags]'NonPublic,Static')
if (!$target -or $target.GetRawConstantValue() -cne $appHash) { throw 'Upgrade binary targets a different build.' }

$page = [IO.File]::ReadAllText("$PSScriptRoot\guide106.html")
$page = $page.Replace('{{icon}}',(ConvertTo-EmbeddedPng "$work\app\art\xiaobing.ico"))
$page = $page.Replace('{{focus}}',(ConvertTo-EmbeddedPng "$work\screenshots\focus.png"))
$page = $page.Replace('{{studio}}',(ConvertTo-EmbeddedPng "$work\screenshots\studio.png"))
$licensePath=Join-Path $work 'LICENSE.md'
$licenseText=[IO.File]::ReadAllText($licensePath)
if(!$licenseText.Contains('小冰桌宠非商业使用许可') -or !$page.Contains('{{license}}')){throw 'Missing license or placeholder.'}
$page=$page.Replace('{{license}}',[Net.WebUtility]::HtmlEncode($licenseText))
if ($page -match '\{\{|<script|(?:src|href)\s*=\s*["''](?:https?:|file:)|[A-Z]:\\' -or [regex]::Matches($page,'<img src="data:image/png;base64,').Count -ne 3) {
    throw 'Invalid or incomplete standalone guide.'
}
$out = [IO.Directory]::CreateDirectory($OutputDirectory).FullName
if ((Get-Item -LiteralPath $out).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Linked output directory.' }
$stage = Join-Path $out ('.package-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($stage)
$helpFile = Join-Path $stage "$prefix-使用说明.html"
$package = Join-Path $stage "$prefix-免安装版.zip"
$patch = Join-Path $stage "$prefix-离线升级.exe"
[IO.File]::WriteAllText($helpFile,$page,$utf8)
[IO.File]::Copy($upgrade,$patch,$false)
if ((Get-ReleaseDigest $patch) -cne $upgradeHash) { throw 'Changed upgrade package.' }
$entries = [ordered]@{
    "$prefix/小冰桌宠.exe" = $app
    "$prefix/使用说明.html" = $helpFile
}
$zip = [IO.Compression.ZipFile]::Open($package,[IO.Compression.ZipArchiveMode]::Create,[Text.Encoding]::UTF8)
try {
    $buildTime = [DateTimeOffset]::new([IO.File]::GetLastWriteTimeUtc($app))
    foreach ($item in $entries.GetEnumerator()) {
        $archived = $zip.CreateEntry($item.Key,[IO.Compression.CompressionLevel]::Optimal)
        $archived.LastWriteTime = $buildTime
        $inputFile = [IO.File]::OpenRead($item.Value)
        try {
            $entryStream = $archived.Open()
            try { $inputFile.CopyTo($entryStream) } finally { $entryStream.Dispose() }
        } finally { $inputFile.Dispose() }
    }
} finally { $zip.Dispose() }

$zip = [IO.Compression.ZipFile]::OpenRead($package)
try {
    if ($zip.Entries.Count -ne $entries.Count) { throw 'Unexpected archive contents.' }
    foreach ($item in $entries.GetEnumerator()) {
        $entry = $zip.GetEntry($item.Key)
        if (!$entry) { throw "Missing entry $($item.Key)" }
        $stream = $entry.Open()
        try { $actual = (Get-FileHash -Algorithm SHA256 -InputStream $stream).Hash } finally { $stream.Dispose() }
        if ($actual -cne (Get-ReleaseDigest $item.Value)) { throw "Hash mismatch $($item.Key)" }
        "PASS $($item.Key) $($entry.Length) SHA256 $actual"
    }
} finally { $zip.Dispose() }
if ((Get-ReleaseDigest $app) -cne $appHash) { throw 'Main binary changed while packaging.' }
$localLicense=Join-Path $stage 'LICENSE.md'
[IO.File]::Copy($licensePath,$localLicense,$false)
$handoff = foreach ($file in @($patch,$package,$helpFile,$localLicense)) {
    $name = [IO.Path]::GetFileName($file)
    $destination = Join-Path $out $name
    if ([IO.File]::Exists($destination)) {
        if ((Get-Item -LiteralPath $destination).Attributes -band [IO.FileAttributes]::ReparsePoint) { throw "Linked destination $name" }
        # A PowerShell null is marshalled as an empty file name in this overload.
        [IO.File]::Replace($file,$destination,[System.Management.Automation.Language.NullString]::Value)
    } else { [IO.File]::Move($file,$destination) }
    (Get-ReleaseDigest $destination) + '  ' + $name
}
[IO.Directory]::Delete($stage,$false)
[IO.File]::WriteAllLines("$PSScriptRoot\SHA256SUMS.txt",[string[]]$handoff,$utf8)
$handoff
'PASS offline upgrade target, 3 embedded images, noncommercial license, 2 ZIP entries, SHA256 integrity'
