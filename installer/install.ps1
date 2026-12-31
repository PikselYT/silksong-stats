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
Write-Host "=== $(Get-ModName) $($Mod.wersja) ===" -ForegroundColor Cyan
Write-Host ""
$game = Get-Game
Write-Host (T "Folder gry: $game" "Game folder: $game")

$needed = @("$($Mod.folder).dll", "PikselytMenu.dll", "mod.json") + @($Mod.pliki)
foreach ($f in $needed) { if (-not (Test-Path -LiteralPath (Join-Path $Here $f))) { Fail (T "Obok instalatora brakuje pliku $f. Najpierw rozpakuj całe archiwum." "The file $f is missing next to the installer. Extract the whole archive first.") } }
if (Test-Path -LiteralPath (Join-Path $game "GameAssembly.dll")) { Fail (T "Ta wersja gry używa IL2CPP, a mod działa tylko z wersją Mono." "This version of the game uses IL2CPP, and the mod only works with the Mono version.") }

$hasBepInEx = Test-Path -LiteralPath (Join-Path $game "BepInEx\core\BepInEx.dll")
$dest = Join-Path $game "BepInEx\plugins\$($Mod.folder)"
if ($DryRun) { Write-Host (T "[próba] mod trafiłby do '$dest'; BepInEx już jest: $hasBepInEx" "[dry run] the mod would go to '$dest'; BepInEx present: $hasBepInEx"); Done 0 }
Assert-GameClosed

try {
    if ($hasBepInEx) {
        Write-Host (T "BepInEx jest już zainstalowany, zostawiam go bez zmian." "BepInEx is already installed, leaving it unchanged.")
    } else {
        $zip = Join-Path $Here $Mod.bepinex.plik
        if (Test-Path -LiteralPath (Join-Path $game "winhttp.dll")) { Fail (T "W folderze gry jest winhttp.dll z innego programu do modów. Usuń go albo zainstaluj BepInEx 5 ręcznie." "The game folder contains winhttp.dll from another mod loader. Remove it or install BepInEx 5 manually.") }
        if (-not (Test-Path -LiteralPath $zip)) { Fail (T "Obok instalatora brakuje archiwum BepInEx. Najpierw rozpakuj całe archiwum." "The BepInEx archive is missing next to the installer. Extract the whole archive first.") }
        if ((Get-Sha256 $zip) -ne $Mod.bepinex.sha256) { Fail (T "Archiwum BepInEx jest uszkodzone. Pobierz paczkę jeszcze raz." "The BepInEx archive is damaged. Download the package again.") }
        Write-Host (T "Instaluję BepInEx $($Mod.bepinex.wersja)..." "Installing BepInEx $($Mod.bepinex.wersja)...")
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
    Fail (T "Windows nie pozwala zapisywać w folderze gry. Kliknij instalator prawym przyciskiem i wybierz 'Uruchom jako administrator'." "Windows does not allow writing to the game folder. Right-click the installer and choose 'Run as administrator'.")
}

Write-Host ""
Write-Host (T "Gotowe!" "Done!") -ForegroundColor Green
Done 0
