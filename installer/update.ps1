# Aktualizacja moda. Zamiast tego pliku uruchom Aktualizuj.bat z folderu moda w grze.
# Sprawdza najnowsze wydanie na GitHubie, pobiera paczkę, sprawdza sumę kontrolną i podmienia pliki moda.
# Ustawień, plików gry i zapisów nie rusza.
param(
    [string]$GameDir = "",
    [string]$Paczki = "",   # wydanie z folderu na dysku zamiast z GitHuba (testy)
    [switch]$Wymus,         # wgraj wydanie jeszcze raz, nawet jeśli wersja się zgadza
    [switch]$NoPause
)

$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
. (Join-Path $Here "wspolne.ps1")
$Mod = Read-Mod $Here
[Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
$agent = @{ "User-Agent" = "aktualizacja-moda" }

Write-Host ""
Write-Host "=== $(T "Aktualizacja" "Update"): $(Get-ModName) ===" -ForegroundColor Cyan
Write-Host ""
$game = Get-Game
$plugin = Join-Path $game "BepInEx\plugins\$($Mod.folder)"
if (-not (Test-Path -LiteralPath (Join-Path $plugin "mod.json"))) { Fail (T "Nie widzę moda w '$plugin'. Zainstaluj go od nowa." "The mod is not in '$plugin'. Install it again.") }
Assert-GameClosed
$installed = [version](Read-Mod $plugin).wersja
Write-Host (T "Zainstalowana wersja: $installed" "Installed version: $installed")

$work = Join-Path ([IO.Path]::GetTempPath()) ("aktualizacja-moda-" + [Guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Force $work | Out-Null
try {
    $pattern = '^' + [regex]::Escape($Mod.folder) + '-(\d+(\.\d+)+)-sam-plugin\.zip$'
    if ($Paczki) {
        $names = @(Get-ChildItem -LiteralPath $Paczki -File | ForEach-Object { $_.Name })
    } else {
        if (-not $Mod.repo) { Fail (T "Ten mod nie ma publicznych wydań." "This mod has no public releases.") }
        try { $release = Invoke-RestMethod -Uri "https://api.github.com/repos/$($Mod.repo)/releases/latest" -UseBasicParsing -Headers $agent }
        catch { Fail (T "Nie udało się połączyć z GitHubem. Sprawdź internet i spróbuj później. ($($_.Exception.Message))" "Could not connect to GitHub. Check your internet connection and try later. ($($_.Exception.Message))") }
        $names = @($release.assets | ForEach-Object { $_.name })
    }
    $zipName = $names | Where-Object { $_ -match $pattern } | Sort-Object { [version]([regex]::Match($_, $pattern).Groups[1].Value) } | Select-Object -Last 1
    if (-not $zipName -or $names -notcontains "SHA256SUMS.txt") { Fail (T "W wydaniu brakuje paczki moda albo sum kontrolnych. Pobierz mod ręcznie ze strony projektu." "The release is missing the mod package or checksums. Download the mod manually from the project page.") }
    $latest = [version]([regex]::Match($zipName, $pattern).Groups[1].Value)
    Write-Host (T "Najnowsze wydanie:    $latest" "Latest release:    $latest")

    if ($latest -gt $installed -or $Wymus) {
        foreach ($n in $zipName, "SHA256SUMS.txt") {
            if ($Paczki) { Copy-Item -LiteralPath (Join-Path $Paczki $n) $work }
            else { Invoke-WebRequest -Uri ($release.assets | Where-Object { $_.name -eq $n }).browser_download_url -OutFile (Join-Path $work $n) -UseBasicParsing -Headers $agent }
        }
        $line = [IO.File]::ReadAllLines((Join-Path $work "SHA256SUMS.txt")) | Where-Object { $_.EndsWith("*$zipName") } | Select-Object -First 1
        $expected = if ($line) { ($line -split '\s+')[0].ToLower() }
        if (-not $expected -or (Get-Sha256 (Join-Path $work $zipName)) -ne $expected) { Fail (T "Suma kontrolna paczki się nie zgadza. Nic nie zostało zmienione, spróbuj ponownie." "The package checksum does not match. Nothing was changed, try again.") }
        Expand-ZipOverwrite (Join-Path $work $zipName) $game $plugin
        Write-Host (T "Zainstalowano wersję $latest." "Version $latest installed.") -ForegroundColor Green
    } else { Write-Host (T "Masz już najnowsze wydanie." "You already have the latest release.") -ForegroundColor Green }
} catch [UnauthorizedAccessException] {
    Fail (T "Windows nie pozwala zapisywać w folderze gry. Kliknij Aktualizuj.bat prawym przyciskiem i wybierz 'Uruchom jako administrator'." "Windows does not allow writing to the game folder. Right-click Aktualizuj.bat and choose 'Run as administrator'.")
} finally { Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue }
Done 0
