# Stats

[Polski](README.pl.md) | [Website](https://pikselyt.github.io/silksong-stats/) | [All Silksong mods](https://pikselyt.github.io/silksong-mods-hub/)

A mod for Hollow Knight: Silksong. It shows enemy and boss health, damage numbers, and the damage of your needle, tools and skills. It only reads data: gameplay and saves are not changed.

![Boss fight with the boss name and a wide health bar at the top of the screen](strona/img/boss-en.jpg)

| Critical hit with damage numbers on | Damage in the inventory |
|---|---|
| ![A gold 18 next to the enemy and 62 / 80 above its health bar](strona/img/critical.jpg) | ![Thread Storm with damage per hit and total at five needle levels](strona/img/inventory-en.jpg) |

## What it does

* **Enemy health:** a bar, a number or both above the enemy you hit, or below it when there is no room. Disappears after four seconds.
* **Boss health:** a wide bar with the name at the top of the screen, for the whole fight. Sleeping and inactive enemies have no bar.
* **Damage numbers:** how much health a hit really took. Critical hits are gold.
* **Needle damage:** below the description in the inventory, at every upgrade level: 5 / 9 / 13 / 17 / 21. The current value is bright, the rest is dimmed.
* **Tool and skill damage:** the same, at five Crafting Kit levels for tools and five needle levels for skills.

## Installation

You need the game on Windows. Close it first.

**All mods in one installer (recommended).** Download [SilksongModsHub.exe](https://github.com/PikselYT/silksong-mods-hub/releases/latest/download/SilksongModsHub.exe), run it, tick *Stats* and press the button. It finds the Steam or GOG version on its own.

**Only this mod.** Download `SilksongStats-setup-<version>.exe` from the [latest release](https://github.com/PikselYT/silksong-stats/releases/latest) and run it. If you prefer to see what you run, download `SilksongStats-<version>.zip`, unpack it and run `Zainstaluj.bat`. It is the same installer as a plain script.

Windows shows a blue window, because the files have no paid signature: *More info*, then *Run anyway*.

## Update

Open the shared installer again. It shows which mods have a newer version. If you use the separate installer, download the new version and run it over the old one. Your settings stay in both cases.

## Removal

Untick *Stats* in the shared installer, or run `Odinstaluj.bat` in `BepInEx\plugins\SilksongStats` in the game folder. The settings of the mod are removed too. The mod does not replace game files.

## Settings

In the game: **Mods > Stats** in the main menu or **Options > Mods > Stats**, also from the pause menu. Changes work at once. The first option, **Whole Mod**, turns the mod off without uninstalling it: the game then behaves as if the mod were not there, and your other settings are kept.

![The Stats screen in the game menu](strona/img/settings-en.jpg)

In this screenshot damage numbers are turned on.

| Option | Values | Default |
|---|---|---|
| **Enemy Health** | Off, Bar, Number, Bar and Number | Bar |
| **Boss Health** | Off, Bar, Number, Bar and Number | Bar |
| **Damage Numbers** | Off, On | Off |
| **Needle Damage** | Off, On | On |
| **Tool and Skill Damage** | Off, On | On |

The mod follows the language of the game: English, German, Spanish, French, Italian, Portuguese, Russian, Japanese, Korean, Simplified and Traditional Chinese, and Polish with the [Polish Translation](https://github.com/PikselYT/silksong-po-polsku). The texts use the vocabulary of the official translations but have not been checked by native speakers, so corrections are welcome.

## How to read the numbers

Damage in the inventory is the base value. It does not include equipped tools (such as Volt Filament), poison or the resistance of a given enemy. The first number is always one hit. Skills that hit many times also show the total:

* "Hit (×5)" is the damage of one hit and the number of hits from one use, "Total" is their sum. The number of hits was measured on an enemy standing still, so a moving one takes less, and an extended Thread Storm deals more.
* Rune Rage has "Max": its nine blasts strike in random places, and in tests 4 to 6 of them hit the same enemy.
* Sharpdart adds three weaker hits after the main one. "Total" includes them.

For Voltvessels and Snare Setter the number is the blast, and for Sting Shard the hit of the trap itself.

These tools have no number, because the game does not store their damage clearly: Conchcutter, Needle Phial, Flea Brew, Linecaster, Rosary Cannon, Warding Bell, Claw Mirror and Claw Mirrors.

A boss is an enemy that the Hunter's Journal asks you to defeat only once and that has at least 150 health. Full health is the highest value the mod has seen since the enemy appeared.

## Other mods

The mod uses BepInEx 5 and shares the *Mods* tab with other PikselYT mods. An existing BepInEx is left as it is. Tested together with the Polish Translation. Game functions that another mod also changes are listed in `Player.log`.

## Tested

31 December 2026, GOG 1.1.33502, BepInEx 5.4.23.6, Windows 11, together with the Polish Translation. Damage of all 27 described tools and skills was compared with what the game passes to the enemy, at the highest Crafting Kit and needle level.

Not tested: Steam, Linux, a longer game and bosses made of several parts. After switching the language with F3 in the Polish Translation, the needle description changes only when you select it again.

## Report a bug

Open an [issue](https://github.com/PikselYT/silksong-stats/issues) with the version of the game and the mod. If something does not work, add `BepInEx\LogOutput.log` from the game folder.

## Building

You need the .NET SDK and the game with BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "game folder"`. The website is in `strona/` as plain HTML.

## Authors

* **PikselYT:** the idea, decisions about how it looks and works, testing in the game.
* **Claude (AI by Anthropic):** code, in-game texts and their translations, installer, website and automated tests in the game.

## License

Code: [MIT](LICENSE). Other components: [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES.md). [Changelog](CHANGELOG.md).

A fan project, not affiliated with Team Cherry. Hollow Knight: Silksong and the game images are the property of Team Cherry.
