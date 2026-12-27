$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
& "$fx\csc.exe" /nologo /utf8output /optimize+ /langversion:5 /target:exe /codepage:65001 "/out:$PSScriptRoot\WizardProof106.exe" /reference:System.Drawing.dll /reference:System.Windows.Forms.dll "/reference:$fx\System.Xaml.dll" "/reference:$fx\WPF\PresentationFramework.dll" "/reference:$fx\WPF\PresentationCore.dll" "/reference:$fx\WPF\WindowsBase.dll" "$PSScriptRoot\WizardProof106.cs"
if($LASTEXITCODE){throw 'Could not build the local wizard check'}
