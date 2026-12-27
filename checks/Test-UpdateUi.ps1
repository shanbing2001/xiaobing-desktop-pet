$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
Push-Location -LiteralPath "$PSScriptRoot\.."
try {
    & "$fx\csc.exe" /nologo /utf8output /optimize+ /langversion:5 /target:exe /codepage:65001 /out:checks\UpdateUiProof.exe "/reference:$fx\System.Xaml.dll" "/reference:$fx\WPF\PresentationFramework.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\WindowsBase.dll" checks\UpdateUiProof.cs app\src\RuntimeTarget.cs
    if($LASTEXITCODE){throw 'Cannot compile update preview'}
    & .\checks\UpdateUiProof.exe
    if($LASTEXITCODE){throw 'Update preview failed'}
} finally {Pop-Location}
