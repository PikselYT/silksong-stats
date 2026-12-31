# Wspólne funkcje instalatora, aktualizacji i odinstalowania. Skrypt wołający ustawia $GameDir, $NoPause, $Here i $Mod.

# Bez tego na Windows z innym językiem komunikaty gubią polskie znaki.
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch { }

function Read-Mod([string]$dir) {
    return [IO.File]::ReadAllText((Join-Path $dir "mod.json"), [Text.Encoding]::UTF8) | ConvertFrom-Json
}

function Done([int]$code) {
    if (-not $NoPause) { Read-Host "Naciśnij Enter, żeby zamknąć" | Out-Null }
    exit $code
}

function Fail([string]$msg) {
    Write-Host ""
    Write-Host "[BŁĄD] $msg" -ForegroundColor Red
    Done 1
}

# Zwykły .NET zamiast Get-FileHash i Expand-Archive: działa w każdym Windows PowerShell.
function Get-Sha256([string]$path) {
    $sha = [Security.Cryptography.SHA256]::Create()
    $stream = [IO.File]::OpenRead($path)
    try { return ([BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLower() }
    finally { $stream.Dispose(); $sha.Dispose() }
}

# Rozpakowuje do $dest i pilnuje, żeby żaden plik nie wyszedł poza $allowed.
function Expand-ZipOverwrite([string]$zipPath, [string]$dest, [string]$allowed = $dest) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $limit = [IO.Path]::GetFullPath($allowed).TrimEnd('\') + '\'
    $zip = [IO.Compression.ZipFile]::OpenRead($zipPath)
    try {
        foreach ($e in $zip.Entries) {
            if ($e.FullName.EndsWith('/')) { continue }
            $target = [IO.Path]::GetFullPath((Join-Path $dest $e.FullName))
            if (-not $target.StartsWith($limit, [StringComparison]::OrdinalIgnoreCase)) { throw "Paczka zawiera plik spoza dozwolonego folderu: $($e.FullName)" }
        }
        foreach ($e in $zip.Entries) {
            if ($e.FullName.EndsWith('/')) { continue }
            $target = [IO.Path]::GetFullPath((Join-Path $dest $e.FullName))
            New-Item -ItemType Directory -Force (Split-Path -Parent $target) | Out-Null
            # działający właśnie plik .bat zostaje w spokoju, jeśli się nie zmienił
            if ($target.EndsWith('.bat') -and (Test-Path -LiteralPath $target)) {
                $s = $e.Open(); $m = New-Object IO.MemoryStream
                try { $s.CopyTo($m) } finally { $s.Dispose() }
                if ([Convert]::ToBase64String([IO.File]::ReadAllBytes($target)) -eq [Convert]::ToBase64String($m.ToArray())) { continue }
            }
            [IO.Compression.ZipFileExtensions]::ExtractToFile($e, $target, $true)
        }
    } finally { $zip.Dispose() }
}

function Test-GameDir($dir) {
    return $dir -and (Test-Path -LiteralPath (Join-Path $dir "$($Mod.gra.exe).exe")) -and
        (Test-Path -LiteralPath (Join-Path $dir "$($Mod.gra.folderDanych)\Managed\Assembly-CSharp.dll"))
}

function Get-SteamLibraries {
    $roots = @()
    foreach ($key in 'HKCU:\Software\Valve\Steam', 'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam', 'HKLM:\SOFTWARE\Valve\Steam') {
        try {
            $p = Get-ItemProperty -Path $key -ErrorAction Stop
            foreach ($n in 'SteamPath', 'InstallPath') { if ($p.$n) { $roots += $p.$n } }
        } catch { }
    }
    foreach ($e in ${env:ProgramFiles(x86)}, $env:ProgramFiles) { if ($e) { $roots += (Join-Path $e 'Steam') } }
    $libs = @()
    foreach ($r in ($roots | Select-Object -Unique)) {
        if (-not (Test-Path $r)) { continue }
        $libs += $r
        $vdf = Join-Path $r 'steamapps\libraryfolders.vdf'
        if (Test-Path $vdf) {
            foreach ($m in [regex]::Matches([IO.File]::ReadAllText($vdf), '"path"\s+"([^"]+)"')) { $libs += $m.Groups[1].Value.Replace('\\', '\') }
        }
    }
    return $libs | Where-Object { Test-Path $_ } | ForEach-Object { [IO.Path]::GetFullPath($_) } | Select-Object -Unique
}

function Get-GogDirs {
    foreach ($key in 'HKLM:\SOFTWARE\WOW6432Node\GOG.com\Games', 'HKLM:\SOFTWARE\GOG.com\Games') {
        if (Test-Path $key) { foreach ($g in Get-ChildItem $key) { $p = (Get-ItemProperty $g.PSPath).path; if ($p) { $p } } }
    }
}

function Find-GameDir {
    if ($GameDir) {
        if (Test-GameDir $GameDir) { return [IO.Path]::GetFullPath($GameDir) }
        Fail "'$GameDir' nie wygląda na folder gry $($Mod.gra.nazwa)."
    }
    # skrypt w folderze gry albo w BepInEx\plugins\<mod>
    foreach ($d in $Here, [IO.Path]::GetFullPath((Join-Path $Here '..\..\..'))) { if (Test-GameDir $d) { return $d } }
    foreach ($lib in Get-SteamLibraries) {
        $d = Join-Path $lib "steamapps\common\$($Mod.gra.folderSteam)"
        if (Test-GameDir $d) { return $d }
    }
    foreach ($d in Get-GogDirs) { if (Test-GameDir $d) { return $d } }
}

function Get-Game {
    $found = Find-GameDir
    if ($found) { return $found }
    if ($NoPause) { Fail "Nie udało się znaleźć gry. Podaj folder: -GameDir `"ścieżka`"." }
    Write-Host "Nie udało się znaleźć gry. Wskaż folder, w którym jest '$($Mod.gra.exe).exe'."
    Add-Type -AssemblyName System.Windows.Forms
    $dlg = New-Object System.Windows.Forms.FolderBrowserDialog
    $dlg.Description = "Wskaż folder gry (ten z plikiem $($Mod.gra.exe).exe)"
    if ($dlg.ShowDialog() -ne [System.Windows.Forms.DialogResult]::OK) { Fail "Nie wybrano folderu." }
    if (-not (Test-GameDir $dlg.SelectedPath)) { Fail "W tym folderze nie ma gry $($Mod.gra.nazwa)." }
    return $dlg.SelectedPath
}

function Assert-GameClosed {
    if (Get-Process -Name $Mod.gra.exe -ErrorAction SilentlyContinue) { Fail "Gra jest uruchomiona. Zamknij ją i spróbuj ponownie." }
}
