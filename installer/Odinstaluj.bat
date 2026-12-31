@echo off
rem Skrypt moze lezec w folderze moda, ktory zaraz usunie. Dlatego dziala z kopii w folderze tymczasowym,
rem a ostatnia linia konczy plik bez czytania go ponownie (po odinstalowaniu tego pliku juz nie ma).
set "MOD_FROM=%~dp0."
set "MOD_TMP=%TEMP%\odinstaluj-mod-%RANDOM%%RANDOM%"
mkdir "%MOD_TMP%"
copy /y "%~dp0uninstall.ps1" "%MOD_TMP%" >nul
copy /y "%~dp0wspolne.ps1" "%MOD_TMP%" >nul
copy /y "%~dp0mod.json" "%MOD_TMP%" >nul
cd /d "%TEMP%"
powershell -NoProfile -ExecutionPolicy Bypass -File "%MOD_TMP%\uninstall.ps1" -From "%MOD_FROM%" %* & rd /s /q "%MOD_TMP%" & (goto) 2>nul
