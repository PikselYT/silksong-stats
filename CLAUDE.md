# Statystyki: zasady pracy

Mod z szablonu `Narzędzia/szablon-moda`. Kolejność pracy i lista kontrolna wydania: skill `mody-do-gier`.

- Nazwa, wersja i dane gry są tylko w `mod.json`.
- Mod dokłada się do funkcji gry (Harmony `Postfix`). Zastąpienie funkcji wymaga powodu w README.
- Zanim mod zmieni stan rozgrywki, musi działać kopia i blokada zapisu (wzór: `szablon-moda/przyklady/silksong/SaveGuard.cs`).
- Plików gry i zdekompilowanego kodu nie wkładać do repo.
- Testy bez gry: `testy\instalator.ps1`. W grze: uruchomić z `-menutest`, wyniki to linie `TEST` w `Player.log`.
- Przed uruchomieniem gry sprawdzić, czy właściciel akurat nie gra. Wydanie tylko za jego zgodą.
