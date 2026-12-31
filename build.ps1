# Buduje mod ze wspólnym menu i pakuje do release\:
#   <folder>-setup-<wersja>.exe         instalator w jednym pliku
#   <folder>-<wersja>.zip               ta sama zawartość do przejrzenia i ręcznego uruchomienia
#   <folder>-<wersja>-sam-plugin.zip    sam mod, do rozpakowania w folderze gry z BepInEx 5; z niego korzysta Aktualizuj.bat
#   SHA256SUMS.txt
# Nazwa, wersja i dane gry są w mod.json. Potrzebne: .NET SDK i gra z zainstalowanym BepInEx 5.
# Uruchom: powershell -ExecutionPolicy Bypass -File build.ps1 [-GameDir "D:\Gry\..."]
param([string]$GameDir = "")

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"
$NoPause = $true
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$Here = $root
. "$root\installer\wspolne.ps1"
$Mod = Read-Mod $root
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

if ($Mod.id -notmatch '^[a-z0-9_.-]+$') { Fail "id w mod.json: tylko małe litery bez polskich znaków, cyfry, kropka, minus." }
if ($Mod.folder -notmatch '^[A-Za-z0-9_-]+$') { Fail "folder w mod.json: tylko litery bez polskich znaków, cyfry, minus." }
$game = (Get-Game).TrimEnd('\')
if (-not (Test-Path "$game\BepInEx\core\BepInEx.dll")) { Fail "W '$game' nie ma BepInEx 5, a jego bibliotek potrzebuje kompilacja." }
$data = Join-Path $game $Mod.gra.folderDanych

function Write-Text([string]$path, [string]$text, [bool]$bom = $false) { [IO.File]::WriteAllText($path, $text, (New-Object Text.UTF8Encoding $bom)) }
function Quote([string]$s) { '"' + $s.Replace('\', '\\').Replace('"', '\"') + '"' }

# Compress-Archive w PowerShellu 5.1 zapisuje ścieżki z odwrotnym ukośnikiem, więc archiwum powstaje ręcznie.
function New-Zip([string]$sourceDir, [string]$zipPath) {
    $base = [IO.Path]::GetFullPath($sourceDir).TrimEnd('\')
    $zip = [IO.Compression.ZipFile]::Open($zipPath, [IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($f in Get-ChildItem -LiteralPath $base -Recurse -File) {
            [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, $f.FullName, $f.FullName.Substring($base.Length + 1).Replace('\', '/'))
        }
    } finally { $zip.Dispose() }
}

# Oba projekty są niezależne, więc kompilują się równolegle.
function Start-Build([string]$project, [string]$name, [string]$version) {
    $log = "$root\build\$name.log"
    $list = "build", $project, "-c", "Release", "-nologo", "-v", "q", "-p:NuGetAudit=false", "-p:GameDir=$game", "-p:DataDir=$data", "-p:TargetFramework=$($Mod.gra.net)", "-p:AssemblyName=$name", "-p:Version=$version", "-p:MenuGra=$($Mod.menu.gra)"
    $p = Start-Process dotnet -ArgumentList ($list | ForEach-Object { "`"$_`"" }) -NoNewWindow -PassThru -RedirectStandardOutput $log
    [void]$p.Handle   # bez tego Windows PowerShell nie zna potem kodu wyjścia
    return [pscustomobject]@{ P = $p; Log = $log; Project = $project }
}

$menuVersion = ([IO.File]::ReadAllText("$root\menu\menu.json") | ConvertFrom-Json).wersja
$build = "$root\build"; $release = "$root\release"
New-Item -ItemType Directory -Force "$build\cache" | Out-Null
foreach ($d in $release, "$build\mod", "$build\menu") { if (Test-Path $d) { Remove-Item $d -Recurse -Force } }

Write-Text "$root\src\ModInfo.g.cs" "namespace PikselytMod { internal static class ModInfo { public const string Id = $(Quote $Mod.id), Nazwa = $(Quote $Mod.nazwa), Wersja = $(Quote $Mod.wersja); } }`n"
Write-Text "$root\menu\MenuInfo.g.cs" "namespace PikselytMenu { internal static class MenuInfo { public const string Id = $(Quote $Mod.menu.id), Wersja = $(Quote $menuVersion); } }`n"
$jobs = @((Start-Build "$root\menu\Menu.csproj" "PikselytMenu" $menuVersion), (Start-Build "$root\src\Mod.csproj" $Mod.folder $Mod.wersja))
foreach ($j in $jobs) { $j.P.WaitForExit() }
foreach ($j in $jobs) { if ($j.P.ExitCode -ne 0) { [IO.File]::ReadAllText($j.Log); throw "kompilacja $($j.Project) nie powiodła się" } }

$bepZip = "$build\cache\$($Mod.bepinex.plik)"
if (-not (Test-Path $bepZip)) { Invoke-WebRequest -Uri $Mod.bepinex.adres -OutFile $bepZip -UseBasicParsing }
if ((Get-Sha256 $bepZip) -ne $Mod.bepinex.sha256) { throw "Zła suma kontrolna BepInEx" }

$name = "$($Mod.folder)-$($Mod.wersja)"
$easy = "$release\$name"
New-Item -ItemType Directory -Force $easy | Out-Null
Copy-Item "$build\mod\$($Mod.folder).dll", "$build\menu\PikselytMenu.dll", "$root\mod.json", "$root\LICENSE" $easy
Copy-Item "$root\installer\*" $easy
if (-not $Mod.repo) { Remove-Item "$easy\Aktualizuj.bat", "$easy\update.ps1" }
foreach ($f in $Mod.pliki) { New-Item -ItemType Directory -Force (Split-Path -Parent "$easy\$f") | Out-Null; Copy-Item "$root\$f" "$easy\$f" }

# paczka z samym modem: to samo bez BepInEx i bez instalatora
$light = "$build\sam-plugin"
if (Test-Path $light) { Remove-Item $light -Recurse -Force }
$pluginDir = "$light\BepInEx\plugins\$($Mod.folder)"
New-Item -ItemType Directory -Force $pluginDir | Out-Null
Copy-Item "$easy\*" $pluginDir -Recurse -Exclude "install.ps1", "Zainstaluj.bat"
New-Zip $light "$release\$name-sam-plugin.zip"

Copy-Item $bepZip, "$root\THIRD-PARTY-NOTICES.md" $easy
$czytaj = @"
$($Mod.nazwa.ToUpper()) $($Mod.wersja) ($($Mod.gra.nazwa))

INSTALACJA
  1. Zamknij grę.
  2. Wypakuj całe archiwum i kliknij dwukrotnie Zainstaluj.bat.
     Jeśli Windows pokaże niebieskie okno: "Więcej informacji", potem "Uruchom mimo to".
  3. Uruchom grę.

ODINSTALOWANIE
  Zamknij grę i uruchom Odinstaluj.bat z folderu BepInEx\plugins\$($Mod.folder) w grze.
"@
if ($Mod.nazwaEn) {
    $czytaj = @"
$($Mod.nazwaEn.ToUpper()) $($Mod.wersja) ($($Mod.gra.nazwa))

INSTALL
  Close the game, extract the whole archive and run Zainstaluj.bat.
  If Windows shows a blue window: "More info", then "Run anyway".

UNINSTALL
  Close the game and run Odinstaluj.bat from BepInEx\plugins\$($Mod.folder) in the game folder.

----------------------------------------

$czytaj
"@
}
if ($Mod.repo) { $czytaj += "`r`n`r`nAKTUALIZACJA`r`n  Zamknij grę i uruchom Aktualizuj.bat z tego samego folderu.`r`n`r`nStrona projektu: https://github.com/$($Mod.repo)" }
Write-Text "$easy\CZYTAJ.txt" (($czytaj -replace "`r?`n", "`r`n") + "`r`n") $true
New-Zip $easy "$release\$name.zip"

$setup = "$release\$($Mod.folder)-setup-$($Mod.wersja).exe"
$info = "$build\SetupInfo.cs"
Write-Text $info "[assembly: System.Reflection.AssemblyTitle($(Quote "$($Mod.nazwa) - instalator"))]`n[assembly: System.Reflection.AssemblyVersion($(Quote "$($Mod.wersja).0"))]`n" $true
$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
& $csc /nologo /target:exe /optimize+ /platform:anycpu "/out:$setup" "/resource:$release\$name.zip,paczka.zip" /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll "$root\installer-exe\Setup.cs" $info
if ($LASTEXITCODE -ne 0) { throw "kompilacja instalatora .exe nie powiodła się" }

$sums = foreach ($f in $setup, "$release\$name.zip", "$release\$name-sam-plugin.zip") { "{0} *{1}" -f (Get-Sha256 $f), (Split-Path -Leaf $f) }
Write-Text "$release\SHA256SUMS.txt" (($sums -join "`n") + "`n")
$sums
