param([switch]$Verify,[switch]$CompileOnly)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath $PSScriptRoot
try {
    $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
    if (-not (Test-Path -LiteralPath "$fx\csc.exe")) {
        $fx = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319'
    }
    $compiler = Join-Path $fx 'csc.exe'
    if (-not (Test-Path -LiteralPath $compiler)) { throw '.NET Framework 4.8 required' }
    [void][IO.Directory]::CreateDirectory((Join-Path $PSScriptRoot 'bin'))
    $flags = @(
        '/nologo', '/codepage:65001', '/langversion:5', '/optimize+', '/platform:anycpu',
        '/win32icon:art\xiaobing.ico', '/win32manifest:src\app.manifest',
        '/resource:..\bin\Worker.exe,Xiaobing.UpdateWorker',
        '/resource:art\fox.png,Fox.png', '/resource:art\extras.png,Extras.png',
        '/resource:art\friends.png,Friends.png', '/resource:art\gifts.png,Gifts.png',
        '/resource:art\deluxe.png,Deluxe.png', '/resource:art\nest.png,Nest.png',
        '/resource:art\wardrobe.png,Wardrobe.png',
        '/resource:art\seasons.png,Seasons.png','/resource:art\toys.png,Toys.png',
        '/resource:art\moon.png,Moon.png','/resource:art\garden.png,Garden.png',
        '/resource:src\Lawn.xaml,Lawn.xaml',
        '/resource:art\spirit.png,Spirit.png','/resource:art\aurora.png,Aurora.png',
        '/resource:src\Studio.xaml,Studio.xaml',
        '/resource:src\House.xaml,House.xaml',
        '/resource:src\Care.xaml,Care.xaml',
        '/resource:src\Soul.xaml,Soul.xaml','/resource:art\soul.png,Soul.png','/resource:art\resonance.png,Resonance.png',
        '/resource:src\Life.xaml,Life.xaml','/resource:art\life.png,Life.png',
        '/resource:art\hearth.png,Hearth.png','/resource:art\room.png,Room.png',
        '/resource:art\furniture.png,Furniture.png',
        '/reference:System.IO.Compression.dll','/reference:System.Runtime.Serialization.dll','/reference:System.Net.Http.dll','/reference:System.Security.dll','/reference:System.Web.Extensions.dll','/resource:art\dawn.png,Dawn.png',
        '/resource:src\Panel.xaml,Panel.xaml', '/reference:System.Windows.Forms.dll',
        '/reference:System.Drawing.dll', "/reference:$fx\System.Xaml.dll",
        "/reference:$fx\WPF\PresentationFramework.dll", "/reference:$fx\WPF\PresentationCore.dll",
        "/reference:$fx\WPF\WindowsBase.dll"
    )
    foreach($a in @(Get-ChildItem -Path art/room?.png,art/cue*.wav)){ $flags+="/resource:art\$($a.Name),$($a.Name)" }
    if ($Verify) {
        $flags += @('/define:VERIFY', '/target:exe', '/out:bin\Check.exe')
        $flags += @(Get-ChildItem -LiteralPath '.\test' -Filter '*.cs' -File | ForEach-Object { $_.FullName })
    } else {
        $flags += @('/target:winexe', '/out:bin\Xiaobing.exe')
    }
    $sources = Get-ChildItem -LiteralPath '.\src' -Filter '*.cs' -File | ForEach-Object { $_.FullName }
    & $compiler @flags @sources
    if ($LASTEXITCODE -ne 0) { throw 'Compilation failed.' }
    if ($Verify -and !$CompileOnly) { & '.\bin\Check.exe'; if ($LASTEXITCODE -ne 0) { throw 'Checks failed.' } }
} finally {
    Pop-Location
}
