# Stats

[Polski](README.pl.md)

A mod for Hollow Knight: Silksong. It shows the numbers the game keeps to itself. It only reads data: gameplay and saves are not changed.

* **Enemy health:** a bar, a number or both above the enemy you hit, or below it when there is no room. Disappears after four seconds.
* **Boss health:** a wide bar with the name at the top of the screen, for the whole fight. Sleeping and inactive enemies have no bar.
* **Damage numbers:** how much health a hit really took. Critical hits are gold.
* **Needle damage:** below the description in the inventory, at every upgrade level: 5 / 9 / 13 / 17 / 21. The current value is bright, the rest is dimmed.
* **Tool and skill damage:** the same, for five pouch upgrade levels, and for needle levels in the case of skills.

The mod follows the language of the game: English, German, Spanish, French, Italian, Portuguese, Russian, Japanese, Korean, Simplified and Traditional Chinese, and Polish with the [Polish translation](https://github.com/PikselYT/silksong-po-polsku). The texts use the vocabulary of the official translations but have not been checked by native speakers, so corrections are welcome.

## Installation

1. Download `SilksongStatystyki-setup-<version>.exe` and run it with the game closed. It finds the Steam or GOG version on its own.
2. Windows shows a blue window, because the file has no paid signature: *More info*, then *Run anyway*.

Prefer to see what you run? Download `SilksongStatystyki-<version>.zip`, unpack it and run `Zainstaluj.bat`. It is the same installer as a plain script.

To remove the mod, run `Odinstaluj.bat` in `BepInEx\plugins\SilksongStatystyki` in the game folder. The mod does not replace game files.

## Settings

In the game: **Mods > Stats** in the main menu or **Options > Mods > Stats**, also from the pause menu. Changes work at once.

Damage in the inventory is the base value. It does not include equipped tools, poison or the resistance of a given enemy. The number is always one hit. Skills that hit many times also show the total. The number of hits was measured on a standing enemy, so a moving one takes less.

Tools whose damage the game does not store clearly have no number.

## Tested

31 December 2026, GOG 1.1.33502, BepInEx 5.4.23.6, Windows 11, together with the Polish translation. Damage of all 27 described tools and skills was compared with what the game passes to the enemy, at the highest pouch and needle level. Not tested: Steam, Linux, a longer game and bosses made of several parts.

## Building

You need the .NET SDK and the game with BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "game folder"`.
