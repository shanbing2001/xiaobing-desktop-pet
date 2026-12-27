[CmdletBinding(DefaultParameterSetName='SelfTest')]
param(
    [Parameter(ParameterSetName='SelfTest')][switch]$SelfTest,
    [Parameter(ParameterSetName='Core',Mandatory=$true)][switch]$Core,
    [Parameter(ParameterSetName='Wizard',Mandatory=$true)][switch]$Wizard
)
$ErrorActionPreference='Stop'
Set-StrictMode -Version Latest
$folder=$PSScriptRoot
$framework=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$compiler=Join-Path $framework 'csc.exe'
$hostPath=Join-Path $folder 'OffscreenChecks.exe'
$mode=if($Core){'Core'}elseif($Wizard){'Wizard'}else{'SelfTest'}
$flag=if($Core){'--core'}elseif($Wizard){'--wizard'}else{'--self-test'}

# Neither the compiler nor the launcher gets a console. Only the three redirected
# pipes will be passed to a child. Copy bytes concurrently without re-encoding.
function Invoke-LocalCheckStage {
    param([string]$Binary,[string]$CommandLine,[IO.Stream]$Stdout,[IO.Stream]$Stderr)
    $p=[Diagnostics.Process]::new()
    try {
        $s=$p.StartInfo
        $s.FileName=$Binary
        $s.Arguments=$CommandLine
        $s.WorkingDirectory=$folder
        $s.UseShellExecute=$false
        $s.CreateNoWindow=$true
        $s.WindowStyle=[Diagnostics.ProcessWindowStyle]::Hidden
        $s.RedirectStandardInput=$true
        $s.RedirectStandardOutput=$true
        $s.RedirectStandardError=$true
        if(-not $p.Start()){throw 'Could not start the local check.'}
        $p.StandardInput.Close()
        $o=$p.StandardOutput.BaseStream.CopyToAsync($Stdout)
        $e=$p.StandardError.BaseStream.CopyToAsync($Stderr)
        $p.WaitForExit()
        [Threading.Tasks.Task]::WaitAll([Threading.Tasks.Task[]]@($o,$e))
        return $p.ExitCode
    } finally {$p.Dispose()}
}

$compileOptions='/nologo /optimize+ /utf8output /langversion:5 /codepage:65001 /target:winexe /platform:anycpu /out:OffscreenChecks.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Xaml.dll'
foreach($lib in @('PresentationFramework.dll','PresentationCore.dll','WindowsBase.dll')){
    $compileOptions+=' /reference:"'+(Join-Path $framework ('WPF\'+$lib))+'"'
}
$out=[IO.MemoryStream]::new()
$err=[IO.MemoryStream]::new()
try {
    $code=Invoke-LocalCheckStage $compiler ($compileOptions+' OffscreenChecks.cs') $out $err
    [Console]::Out.Write([Text.Encoding]::UTF8.GetString($out.ToArray()))
    [Console]::Error.Write([Text.Encoding]::UTF8.GetString($err.ToArray()))
    if($code -ne 0){exit $code}
} finally {$out.Dispose();$err.Dispose()}

$name='{0}-{1}-{2}' -f $mode,[DateTime]::Now.ToString('yyyyMMdd-HHmmss'),[Guid]::NewGuid().ToString('N').Substring(0,8)
$stdoutPath=Join-Path $folder ($name+'.stdout.log')
$stderrPath=Join-Path $folder ($name+'.stderr.log')
Write-Host "stdout = $stdoutPath"
Write-Host "stderr = $stderrPath"
$out=[IO.File]::Open($stdoutPath,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::Read)
try {
    $err=[IO.File]::Open($stderrPath,[IO.FileMode]::CreateNew,[IO.FileAccess]::Write,[IO.FileShare]::Read)
    try {
        $code=Invoke-LocalCheckStage $hostPath $flag $out $err
    } finally {$err.Dispose()}
} finally {$out.Dispose()}
[Console]::Out.Write([IO.File]::ReadAllText($stdoutPath))
[Console]::Error.Write([IO.File]::ReadAllText($stderrPath))
if($mode -eq 'SelfTest' -and $code -eq 0){
    if(-not [IO.File]::ReadAllText($stdoutPath).Contains('PASS private HWND') -or
       -not [IO.File]::ReadAllText($stderrPath).Contains('PASS redirected fixture stderr')){
        throw 'The redirected fixture streams did not match.'
    }
    Write-Host 'PASS the isolated fixture returned 73 and both output streams arrived.'
}
exit $code
