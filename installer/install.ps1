# Instalator moda. Zamiast tego pliku uruchom Zainstaluj.bat.
#   1. znajduje folder gry (Steam, GOG) albo prosi o wskazanie
#   2. wgrywa BepInEx (program wczytujący mody) z dołączonego archiwum, jeśli go jeszcze nie ma
#   3. kopiuje mod do BepInEx\plugins
param([string]$GameDir = "", [switch]$NoPause, [switch]$DryRun)

$ErrorActionPreference = "Stop"
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $Here "wspolne.ps1")
$Mod = Read-Mod $Here

Write-Host ""
Write-Host "=== $($Mod.nazwa) $($Mod.wersja) ===" -ForegroundColor Cyan
Write-Host ""
$game = Get-Game
Write-Host "Folder gry: $game"

$needed = @("$($Mod.folder).dll", "PikselytMenu.dll", "mod.json") + @($Mod.pliki)
foreach ($f in $needed) { if (-not (Test-Path -LiteralPath (Join-Path $Here $f))) { Fail "Obok instalatora brakuje pliku $f. Najpierw rozpakuj całe archiwum." } }
if (Test-Path -LiteralPath (Join-Path $game "GameAssembly.dll")) { Fail "Ta wersja gry używa IL2CPP, a mod działa tylko z wersją Mono." }

$hasBepInEx = Test-Path -LiteralPath (Join-Path $game "BepInEx\core\BepInEx.dll")
$dest = Join-Path $game "BepInEx\plugins\$($Mod.folder)"
if ($DryRun) { Write-Host "[próba] mod trafiłby do '$dest'; BepInEx już jest: $hasBepInEx"; Done 0 }
Assert-GameClosed

try {
    if ($hasBepInEx) {
        Write-Host "BepInEx jest już zainstalowany, zostawiam go bez zmian."
    } else {
        $zip = Join-Path $Here $Mod.bepinex.plik
        if (Test-Path -LiteralPath (Join-Path $game "winhttp.dll")) { Fail "W folderze gry jest winhttp.dll z innego programu do modów. Usuń go albo zainstaluj BepInEx 5 ręcznie." }
        if (-not (Test-Path -LiteralPath $zip)) { Fail "Obok instalatora brakuje archiwum BepInEx. Najpierw rozpakuj całe archiwum." }
        if ((Get-Sha256 $zip) -ne $Mod.bepinex.sha256) { Fail "Archiwum BepInEx jest uszkodzone. Pobierz paczkę jeszcze raz." }
        Write-Host "Instaluję BepInEx $($Mod.bepinex.wersja)..."
        Expand-ZipOverwrite $zip $game
        # po tym odinstalator pozna, że może usunąć także BepInEx
        [IO.File]::WriteAllText((Join-Path $game "BepInEx\.installed_by_pikselyt"), "BepInEx $($Mod.bepinex.wersja)")
    }
    New-Item -ItemType Directory -Force $dest | Out-Null
    foreach ($f in $needed + @("wspolne.ps1", "uninstall.ps1", "Odinstaluj.bat", "update.ps1", "Aktualizuj.bat", "LICENSE")) {
        $from = Join-Path $Here $f
        if (-not (Test-Path -LiteralPath $from)) { continue }
        $to = Join-Path $dest $f
        New-Item -ItemType Directory -Force (Split-Path -Parent $to) | Out-Null
        Copy-Item -LiteralPath $from $to -Force
    }
} catch [UnauthorizedAccessException] {
    Fail "Windows nie pozwala zapisywać w folderze gry. Kliknij instalator prawym przyciskiem i wybierz 'Uruchom jako administrator'."
}

Write-Host ""
Write-Host "Gotowe!" -ForegroundColor Green
Done 0
