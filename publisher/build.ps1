# Compile the manifest tool only. This script never signs a release or reads a key file.
$ErrorActionPreference='Stop'
Push-Location -LiteralPath "$PSScriptRoot\.."
try {
    [void][IO.Directory]::CreateDirectory((Join-Path (Get-Location).ProviderPath 'bin'))
    $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    $sources=@('app\src\RuntimeTarget.cs','app\src\ReleaseInfo.cs','app\src\UpdateKey.g.cs',
        'app\src\UpdateFiles.cs','app\src\UpdatePackage.cs','app\src\PatchData.cs','publisher\Diff.cs','publisher\ChannelPack.cs')
    & "$fx\csc.exe" /nologo /optimize+ /utf8output /codepage:65001 /langversion:5 /platform:anycpu /target:exe /out:bin\ChannelPack.exe /reference:System.Security.dll /reference:System.IO.Compression.dll @sources
    if($LASTEXITCODE){throw 'Could not compile ChannelPack.'}
    'Built bin\ChannelPack.exe. See docs\BUILD.md for offline verification.'
} finally {Pop-Location}
