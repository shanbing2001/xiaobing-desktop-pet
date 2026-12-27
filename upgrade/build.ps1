# Supply only original, unmodified baselines. The generator checks their SHA-256.
param(
  [string]$Python='python',
  [string]$BaselineDirectory=(Join-Path $PSScriptRoot '..\baselines'),
  [string]$Target=(Join-Path $PSScriptRoot '..\app\bin\Xiaobing.exe'),
  [switch]$TestBuild
)
$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$app=(Resolve-Path -LiteralPath $Target).ProviderPath
$versions=[ordered]@{'10.5.0'=10500;'10.5.1'=10501;'10.5.2'=10502;'10.5.3'=10503;'10.6.0'=10600;'10.6.1'=10601}
$sources=@()
$available=@()
foreach($version in $versions.Keys){
    $file=Join-Path $BaselineDirectory ($version+'.exe')
    if(Test-Path -LiteralPath $file -PathType Leaf){
        $sources+=(Resolve-Path -LiteralPath $file).ProviderPath
        $available+=$versions[$version]
    } else { $sources+='-' }
}
if(!$available.Count){throw 'Supply at least one original executable, e.g. baselines\10.6.1.exe. See docs/BUILD.md.'}
if($TestBuild -and $available.Count -ne $versions.Count){throw 'The complete offline upgrade test suite requires all six original files.'}
Push-Location -LiteralPath $PSScriptRoot
try {
  $identity=[Reflection.AssemblyName]::GetAssemblyName($app)
  $meta=(Get-Item -LiteralPath $app).VersionInfo
  if($meta.FileVersion -ne '10.6.2.0' -or $identity.Version.ToString() -ne '10.6.2.0' -or
     $identity.Name -ne 'Xiaobing' -or $meta.ProductName -ne '小冰桌宠' -or $meta.FileDescription -ne '小冰桌宠'){
    throw 'Expected the Xiaobing 10.6.2.0 application.'
  }
  $targetHash = (Get-FileHash -LiteralPath $app -Algorithm SHA256).Hash
  & $Python make.py @sources $app
  if ($LASTEXITCODE -ne 0) { throw 'Offline delta generation failed.' }
  $refs = @(
    '/nologo','/optimize+','/utf8output','/codepage:65001','/langversion:5','/platform:anycpu',
    '/win32manifest:..\app\src\app.manifest','/win32icon:..\app\art\xiaobing.ico',
    "/reference:$fx\System.Xaml.dll",
    "/reference:$fx\WPF\PresentationFramework.dll",
    "/reference:$fx\WPF\PresentationCore.dll",
    "/reference:$fx\WPF\WindowsBase.dll",
    "/reference:$fx\WPF\UIAutomationProvider.dll",
    "/reference:$fx\WPF\UIAutomationTypes.dll",
    '..\app\src\RuntimeTarget.cs','..\app\src\InstallLocation.cs','UpdateUI.cs','WizardSurface106.cs','Upgrade.cs','Payload.g.cs','Version.cs'
  )
  foreach($id in $available){$refs+="/resource:from$id.gz,From$id.gz"}
  & "$fx\csc.exe" /target:winexe /out:Upgrade.exe @refs
  if ($LASTEXITCODE -ne 0) { throw 'Upgrade.exe build failed.' }
  $built=[Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $PSScriptRoot 'Upgrade.exe')))
  $flags=[Reflection.BindingFlags]'NonPublic,Static'
  $engine=$built.GetType('Upgrade',$true)
  if($built.GetName().Version.ToString() -ne '10.6.2.0' -or (Get-Item -LiteralPath .\Upgrade.exe).VersionInfo.FileVersion -ne '10.6.2.0' -or
     $engine.GetField('NewHash',$flags).GetRawConstantValue() -cne $targetHash -or
     $engine.GetField('NewVersion',$flags).GetRawConstantValue() -ne 10602 -or
     (($built.GetManifestResourceNames() | Sort-Object) -join ',') -cne (($available | ForEach-Object {"From$_.gz"}) -join ',')){
    throw 'Unexpected version, payloads or target in Upgrade.exe.'
  }
  if ($TestBuild) {
    & "$fx\csc.exe" /target:exe /out:CheckDelta.exe /define:DELTA_TEST /main:CheckDelta @refs CheckDelta.cs
    if ($LASTEXITCODE -ne 0) { throw 'Six-baseline delta tests did not compile.' }
    & .\CheckDelta.exe @sources $app
    if ($LASTEXITCODE -ne 0) { throw 'Six-baseline delta tests failed.' }
  }
  if ($targetHash -ne (Get-FileHash -LiteralPath $app -Algorithm SHA256).Hash) {
    throw 'Target application was rebuilt during checks. Rebuild Upgrade.exe before release.'
  }
  Get-Item -LiteralPath .\Upgrade.exe | Select-Object Name, Length
  (Get-FileHash -LiteralPath .\Upgrade.exe -Algorithm SHA256).Hash
} finally { Pop-Location }
