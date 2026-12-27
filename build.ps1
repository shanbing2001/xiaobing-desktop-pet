param([ValidateSet('App','Verify','All')][string]$Part='All',
      [ValidateSet('Current','Core','Quick','AI','Growth','Export','All')][string]$Suite='All')
$ErrorActionPreference='Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    if (!(Test-Path -LiteralPath "$fx\csc.exe")) {throw 'Requires .NET Framework 4.8 x64.'}
    $flags=@('/nologo','/optimize+','/utf8output','/codepage:65001','/langversion:5','/platform:anycpu','/win32manifest:app\src\app.manifest','/reference:System.Security.dll',"/reference:$fx\System.Xaml.dll","/reference:$fx\WPF\PresentationFramework.dll","/reference:$fx\WPF\PresentationCore.dll","/reference:$fx\WPF\WindowsBase.dll")
    $shared=@('app\src\RuntimeTarget.cs','app\src\ReleaseInfo.cs','app\src\UpdateFiles.cs','app\src\UpdateKey.g.cs')
    [void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'bin'))
    if($Part -ne 'Verify' -or !(Test-Path -LiteralPath '.\bin\Worker.exe')){
        & "$fx\csc.exe" @flags /target:winexe /out:bin\Worker.exe @shared worker\Worker.cs
        if ($LASTEXITCODE) { throw 'Worker compilation failed' }
    }
    if($Part -ne 'Verify'){
        & .\app\build.ps1
        $app=Get-Item -LiteralPath '.\app\bin\Xiaobing.exe'
        if($app.VersionInfo.FileVersion -ne '10.6.2.0'){throw 'Unexpected version'}
        "Xiaobing $($app.VersionInfo.FileVersion) SHA256 $((Get-FileHash -LiteralPath $app.FullName).Hash)"
    }
    if($Part -eq 'App'){return}
    $tests=@{Current='FOX_CURRENT';Core='';AI='FOX_AI_VERIFY';Growth='FOX_BLOOM_VERIFY';Export='FOX_LOCAL_EXPORTS'}
    $cases=switch($Suite){'All'{@('Current','AI','Growth','Export','Core')};'Quick'{@('Current','AI','Growth','Export')};default{@($Suite)}}
    $saved=@{}
    foreach($v in (Get-ChildItem Env: | Where-Object {$_.Name -like 'FOX_*'})){
        $saved[$v.Name]=$v.Value
        [Environment]::SetEnvironmentVariable($v.Name,$null,'Process')
    }
    try {
        $built=$false
        foreach($case in $cases){
            "Test $case"
            $flag=$tests[$case]
            if($flag){[Environment]::SetEnvironmentVariable($flag,'1','Process')}
            try {
                if(!$built){
                    & .\app\build.ps1 -Verify -CompileOnly
                    $built=$true
                }
                if($case -eq 'Core'){
                    & .\checks\offscreen\Run-Offscreen.ps1 -Core
                    if($LASTEXITCODE){throw "Isolated core tests failed ($LASTEXITCODE)"}
                } else {
                    & .\app\bin\Check.exe
                    if($LASTEXITCODE){throw "Failed test $case"}
                }
            } finally {
                if($flag){[Environment]::SetEnvironmentVariable($flag,$null,'Process')}
            }
        }
    } finally {
        foreach($name in $saved.Keys){[Environment]::SetEnvironmentVariable($name,$saved[$name],'Process')}
    }
} finally {Pop-Location}
