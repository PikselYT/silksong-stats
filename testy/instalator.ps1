# Testy instalatora na atrapie folderu gry. Nie dotyka prawdziwej gry ani internetu.
# Uruchom: powershell -NoProfile -ExecutionPolicy Bypass -File testy\instalator.ps1
# Bez parametru części działają równolegle, każda we własnym folderze tymczasowym.
param([ValidateSet("", "podstawy", "stackowanie", "odmowy", "aktualizacja")][string]$Czesc = "")
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch { }
if (-not $Czesc) {
    $me = $MyInvocation.MyCommand.Path
    $jobs = foreach ($c in "podstawy", "stackowanie", "odmowy", "aktualizacja") {
        $out = [IO.Path]::GetTempFileName()
        $p = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$me`" -Czesc $c" -NoNewWindow -PassThru -RedirectStandardOutput $out
        [void]$p.Handle   # bez tego Windows PowerShell nie zna potem kodu wyjścia
        [pscustomobject]@{ P = $p; Out = $out }
    }
    $zle = 0
    foreach ($j in $jobs) {
        $j.P.WaitForExit()
        [IO.File]::ReadAllText($j.Out, [Text.Encoding]::UTF8).TrimEnd()
        Remove-Item $j.Out
        if ($j.P.ExitCode -ne 0) { $zle++ }
    }
    if ($zle) { Write-Host "Części z błędami: $zle" -ForegroundColor Red; exit 1 }
    exit 0
}
$root = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$praca = Join-Path ([IO.Path]::GetTempPath()) ("szablon-moda-test-" + [Guid]::NewGuid().ToString("N").Substring(0, 8))
$script:bledy = 0
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

function Sprawdz([string]$co, $warunek) {
    if ($warunek) { Write-Host "  ok    $co" } else { Write-Host "  BŁĄD  $co" -ForegroundColor Red; $script:bledy++ }
}
function Zapisz([string]$plik, [string]$tekst) {
    New-Item -ItemType Directory -Force (Split-Path -Parent $plik) | Out-Null
    [IO.File]::WriteAllText($plik, $tekst, (New-Object Text.UTF8Encoding $false))
}
function Suma([string]$plik) { (Get-FileHash $plik -Algorithm SHA256).Hash.ToLower() }
function Nowa-Gra([string]$nazwa) {
    $gra = Join-Path $praca "Gry żółte\$nazwa"
    Zapisz (Join-Path $gra "Gra Testowa.exe") "atrapa"
    Zapisz (Join-Path $gra "Dane Gry\Managed\Assembly-CSharp.dll") "atrapa"
    return $gra
}
# Paczka moda taka, jaką robi build.ps1, tylko z atrapami bibliotek.
function Nowa-Paczka([string]$folder, [string]$wersja = "1.0.0") {
    $p = Join-Path $praca "paczki\$folder-$wersja"
    New-Item -ItemType Directory -Force $p | Out-Null
    Copy-Item "$root\installer\*" $p
    Copy-Item $bep $p
    Zapisz "$p\$folder.dll" "mod $wersja"
    Zapisz "$p\PikselytMenu.dll" "menu"
    Zapisz "$p\dane.txt" "dane $wersja"
    $m = [ordered]@{ id = "pikselyt.$($folder.ToLower())"; nazwa = "Próba $folder"; folder = $folder; wersja = $wersja; repo = "PikselYT/proba"; pliki = @("dane.txt")
        menu = @{ id = "pikselyt.test.menu"; wersja = "1.0.0" }
        gra = @{ nazwa = "Gra Testowa"; exe = "Gra Testowa"; folderDanych = "Dane Gry"; folderSteam = "Nie Ma Takiej"; net = "netstandard2.1" }
        bepinex = @{ wersja = "5"; plik = "bep.zip"; adres = ""; sha256 = (Suma $bep) } }
    Zapisz "$p\mod.json" ($m | ConvertTo-Json -Depth 5)
    return $p
}
function Uruchom([string]$skrypt, [string[]]$arg) {
    $tekst = & powershell -NoProfile -ExecutionPolicy Bypass -File $skrypt @arg -NoPause 2>&1 | Out-String
    return [pscustomobject]@{ Kod = $LASTEXITCODE; Tekst = $tekst }
}

try {
    # atrapa archiwum BepInEx
    Zapisz "$praca\bep\winhttp.dll" "bep"
    Zapisz "$praca\bep\doorstop_config.ini" "bep"
    Zapisz "$praca\bep\BepInEx\core\BepInEx.dll" "bep"
    $bep = "$praca\bep.zip"
    [IO.Compression.ZipFile]::CreateFromDirectory("$praca\bep", $bep)
    $a = Nowa-Paczka "ModA"; $b = Nowa-Paczka "ModB"

    if ($Czesc -eq "podstawy") {
    Write-Host "Czysta gra"
    $gra = Nowa-Gra "Czysta"
    $w = Uruchom "$a\install.ps1" @("-GameDir", $gra)
    Sprawdz "instalator kończy się powodzeniem" ($w.Kod -eq 0)
    Sprawdz "jest BepInEx i znacznik" ((Test-Path "$gra\BepInEx\core\BepInEx.dll") -and (Test-Path "$gra\BepInEx\.installed_by_pikselyt"))
    foreach ($f in "ModA.dll", "PikselytMenu.dll", "mod.json", "dane.txt", "Odinstaluj.bat", "uninstall.ps1", "wspolne.ps1", "Aktualizuj.bat") {
        Sprawdz "w folderze moda jest $f" (Test-Path "$gra\BepInEx\plugins\ModA\$f") }

    } elseif ($Czesc -eq "stackowanie") {
    Write-Host "Dwa mody, usuwane w obu kolejnościach"
    foreach ($kolejnosc in @("ModA", "ModB"), @("ModB", "ModA")) {
        $gra = Nowa-Gra ("Dwa-" + $kolejnosc[0])
        Uruchom "$a\install.ps1" @("-GameDir", $gra) | Out-Null
        Uruchom "$b\install.ps1" @("-GameDir", $gra) | Out-Null
        foreach ($m in $kolejnosc) { Zapisz "$gra\BepInEx\config\pikselyt.$($m.ToLower()).cfg" "x"; Zapisz "$gra\BepInEx\config\pikselyt.$($m.ToLower()).rekordy.txt" "x" }
        Zapisz "$gra\BepInEx\config\pikselyt.test.menu.cfg" "x"
        $pierwszy, $drugi = $kolejnosc
        Uruchom "$gra\BepInEx\plugins\$pierwszy\uninstall.ps1" @("-GameDir", $gra, "-RemoveBepInEx") | Out-Null
        Sprawdz "$pierwszy usunięty z ustawieniami" (-not (Test-Path "$gra\BepInEx\plugins\$pierwszy") -and -not (Test-Path "$gra\BepInEx\config\pikselyt.$($pierwszy.ToLower()).*") -and (Test-Path "$gra\BepInEx\config\pikselyt.$($drugi.ToLower()).rekordy.txt"))
        Sprawdz "$drugi, menu i BepInEx zostają" ((Test-Path "$gra\BepInEx\plugins\$drugi\PikselytMenu.dll") -and (Test-Path "$gra\BepInEx\config\pikselyt.test.menu.cfg") -and (Test-Path "$gra\winhttp.dll"))
        Uruchom "$gra\BepInEx\plugins\$drugi\uninstall.ps1" @("-GameDir", $gra, "-RemoveBepInEx") | Out-Null
        Sprawdz "po ostatnim modzie nie ma śladu" (-not (Test-Path "$gra\BepInEx") -and -not (Test-Path "$gra\winhttp.dll") -and (Test-Path "$gra\Gra Testowa.exe"))
    }

    } elseif ($Czesc -eq "odmowy") {
    Write-Host "Gra z cudzym BepInEx i cudzym modem"
    $gra = Nowa-Gra "Cudzy"
    Zapisz "$gra\BepInEx\core\BepInEx.dll" "cudzy"
    Zapisz "$gra\BepInEx\plugins\Cudzy\Cudzy.dll" "cudzy"
    Uruchom "$a\install.ps1" @("-GameDir", $gra) | Out-Null
    Sprawdz "cudzy BepInEx nietknięty, bez znacznika" (([IO.File]::ReadAllText("$gra\BepInEx\core\BepInEx.dll") -eq "cudzy") -and -not (Test-Path "$gra\BepInEx\.installed_by_pikselyt"))
    Push-Location $gra
    cmd /c "`"$gra\BepInEx\plugins\ModA\Odinstaluj.bat`" -NoPause -RemoveBepInEx" | Out-Null
    Pop-Location
    Sprawdz "Odinstaluj.bat usuwa tylko nasz mod" (-not (Test-Path "$gra\BepInEx\plugins\ModA") -and (Test-Path "$gra\BepInEx\plugins\Cudzy\Cudzy.dll"))

    $gra = Nowa-Gra "Patcher"
    Uruchom "$a\install.ps1" @("-GameDir", $gra) | Out-Null
    Zapisz "$gra\BepInEx\patchers\Cudzy.dll" "cudzy"
    Uruchom "$gra\BepInEx\plugins\ModA\uninstall.ps1" @("-GameDir", $gra, "-RemoveBepInEx") | Out-Null
    Sprawdz "cudzy plik w patchers zostaje razem z BepInEx" (-not (Test-Path "$gra\BepInEx\plugins\ModA") -and (Test-Path "$gra\BepInEx\patchers\Cudzy.dll") -and (Test-Path "$gra\winhttp.dll"))

    Write-Host "Odmowy"
    $gra = Nowa-Gra "Winhttp"; Zapisz "$gra\winhttp.dll" "cudzy"
    $w = Uruchom "$a\install.ps1" @("-GameDir", $gra)
    Sprawdz "cudzy winhttp.dll: odmowa bez zmian" ($w.Kod -eq 1 -and -not (Test-Path "$gra\BepInEx") -and [IO.File]::ReadAllText("$gra\winhttp.dll") -eq "cudzy")
    $gra = Nowa-Gra "Il2cpp"; Zapisz "$gra\GameAssembly.dll" "x"
    $w = Uruchom "$a\install.ps1" @("-GameDir", $gra)
    Sprawdz "IL2CPP: odmowa" ($w.Kod -eq 1 -and -not (Test-Path "$gra\BepInEx"))
    $gra = Nowa-Gra "Uszkodzone"
    $zle = Nowa-Paczka "ModZ"; Zapisz "$zle\bep.zip" "to nie jest archiwum"
    $w = Uruchom "$zle\install.ps1" @("-GameDir", $gra)
    Sprawdz "uszkodzone archiwum: odmowa" ($w.Kod -eq 1 -and -not (Test-Path "$gra\BepInEx"))
    $w = Uruchom "$a\install.ps1" @("-GameDir", $praca)
    Sprawdz "zły folder: odmowa" ($w.Kod -eq 1)

    } elseif ($Czesc -eq "aktualizacja") {
    Write-Host "Aktualizacja"
    $gra = Nowa-Gra "Aktualizacja"
    Uruchom "$a\install.ps1" @("-GameDir", $gra) | Out-Null
    $cfg = "$gra\BepInEx\config\pikselyt.moda.cfg"; Zapisz $cfg "moje ustawienia"
    $nowa = Nowa-Paczka "ModA" "1.1.0"
    $wydanie = "$praca\wydanie"; $zip = "$wydanie\ModA-1.1.0-sam-plugin.zip"
    New-Item -ItemType Directory -Force "$praca\lekka\BepInEx\plugins\ModA", $wydanie | Out-Null
    Copy-Item "$nowa\*" "$praca\lekka\BepInEx\plugins\ModA" -Exclude "bep.zip"
    [IO.Compression.ZipFile]::CreateFromDirectory("$praca\lekka", $zip)
    $skrypt = "$gra\BepInEx\plugins\ModA\update.ps1"; $dll = "$gra\BepInEx\plugins\ModA\ModA.dll"
    Zapisz "$wydanie\SHA256SUMS.txt" ("0" * 64 + " *ModA-1.1.0-sam-plugin.zip`n")
    $w = Uruchom $skrypt @("-Paczki", $wydanie)
    Sprawdz "zła suma: odmowa, stara wersja zostaje" ($w.Kod -eq 1 -and [IO.File]::ReadAllText($dll) -eq "mod 1.0.0")
    Zapisz "$wydanie\SHA256SUMS.txt" ((Suma $zip) + " *ModA-1.1.0-sam-plugin.zip`n")
    $w = Uruchom $skrypt @("-Paczki", $wydanie)
    Sprawdz "nowa wersja wgrana, ustawienia zostają" ($w.Kod -eq 0 -and [IO.File]::ReadAllText($dll) -eq "mod 1.1.0" -and [IO.File]::ReadAllText($cfg) -eq "moje ustawienia")
    $w = Uruchom $skrypt @("-Paczki", $wydanie)
    Sprawdz "druga próba: nic do zrobienia" ($w.Kod -eq 0 -and $w.Tekst -match "najnowsze|latest release")
    }
} finally { Remove-Item $praca -Recurse -Force -ErrorAction SilentlyContinue }

if ($script:bledy) { Write-Host "Błędów: $($script:bledy)" -ForegroundColor Red; exit 1 }
Write-Host "Część ${Czesc}: wszystko działa." -ForegroundColor Green
exit 0
