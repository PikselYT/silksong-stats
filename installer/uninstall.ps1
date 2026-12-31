# Odinstalowuje mod. Zamiast tego pliku uruchom Odinstaluj.bat.
param(
    [string]$GameDir = "",
    [string]$From = "",      # folder, z którego uruchomiono Odinstaluj.bat (sam skrypt działa z kopii w folderze tymczasowym)
    [switch]$NoPause,
    [switch]$RemoveBepInEx   # usuwa BepInEx bez pytania (tylko jeśli wgrał go nasz instalator i nie ma innych modów)
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$Here = if ($From) { [IO.Path]::GetFullPath($From) } else { $scriptDir }
. (Join-Path $scriptDir "wspolne.ps1")
$Mod = Read-Mod $scriptDir

Write-Host ""
Write-Host "=== $(T "Usuwanie" "Uninstalling"): $(Get-ModName) ===" -ForegroundColor Cyan
$game = Get-Game
Assert-GameClosed
Write-Host (T "Folder gry: $game" "Game folder: $game")

$bepInEx = Join-Path $game "BepInEx"
$plugins = Join-Path $bepInEx "plugins"
# Windows nie usuwa folderu bieżącego
Set-Location ([IO.Path]::GetTempPath())
[Environment]::CurrentDirectory = [IO.Path]::GetTempPath()
# ustawienia i inne pliki moda w config, np. rekordy: wszystkie zaczynają się od jego identyfikatora
$config = Join-Path $bepInEx "config"
$toRemove = @(Join-Path $plugins $Mod.folder)
if (Test-Path -LiteralPath $config) { $toRemove += @(Get-ChildItem -LiteralPath $config -File | Where-Object { $_.Name.StartsWith("$($Mod.id).") } | ForEach-Object { $_.FullName }) }
foreach ($p in $toRemove) { if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Recurse -Force } }
Write-Host (T "Mod usunięty." "Mod removed.")

# ustawienia wspólnego menu znikają z ostatnim modem, który je niósł
$otherMenu = (Test-Path -LiteralPath $plugins) -and (Get-ChildItem -LiteralPath $plugins -Recurse -Filter "PikselytMenu.dll" | Select-Object -First 1)
$menuConfig = Join-Path $bepInEx "config\$($Mod.menu.id).cfg"
if (-not $otherMenu -and (Test-Path -LiteralPath $menuConfig)) { Remove-Item -LiteralPath $menuConfig -Force }

# patchers to drugie miejsce, w którym BepInEx trzyma cudze mody
$otherMods = $plugins, (Join-Path $bepInEx "patchers") | Where-Object { Test-Path -LiteralPath $_ } | Get-ChildItem -Force | Select-Object -First 1
$ours = (Test-Path -LiteralPath $bepInEx) -and (Get-ChildItem -LiteralPath $bepInEx -Force -Filter ".installed_by_*" | Select-Object -First 1)
if ($ours -and -not $otherMods) {
    $answer = if ($RemoveBepInEx) { "t" } elseif ($NoPause) { "n" } else { Read-Host (T "BepInEx wgrał nasz instalator, a innych modów nie ma. Usunąć go też? (t/N)" "BepInEx was added by our installer and no other mods are left. Remove it too? (y/N)") }
    if ($answer -match '^[tTyY]') {
        foreach ($item in 'winhttp.dll', 'doorstop_config.ini', '.doorstop_version', 'changelog.txt', 'BepInEx') {
            $p = Join-Path $game $item
            if (Test-Path -LiteralPath $p) { Remove-Item -LiteralPath $p -Recurse -Force }
        }
        Write-Host (T "BepInEx usunięty." "BepInEx removed.")
    }
} else { Write-Host (T "BepInEx zostaje bez zmian." "BepInEx stays unchanged.") }

Write-Host ""
Write-Host (T "Gotowe." "Done.") -ForegroundColor Green
Done 0
