# Statystyki

[English](README.md) | [Strona](https://pikselyt.github.io/silksong-stats/pl/) | [Wszystkie mody do Silksonga](https://pikselyt.github.io/silksong-mods-hub/pl/)

Mod do gry Hollow Knight: Silksong. Pokazuje zdrowie przeciwników i bossów, liczby obrażeń oraz obrażenia igły, narzędzi i umiejętności. Tylko odczytuje dane: nie zmienia rozgrywki ani zapisów.

![Walka z bossem, na górze ekranu jego imię i szeroki pasek zdrowia](strona/img/boss-pl.jpg)

| Cios krytyczny przy włączonych liczbach obrażeń | Obrażenia w ekwipunku |
|---|---|
| ![Złota liczba 18 obok przeciwnika i 62 / 80 nad jego paskiem zdrowia](strona/img/critical.jpg) | ![Burza Nici z obrażeniami na cios i łącznie na pięciu poziomach igły](strona/img/inventory-pl.jpg) |

## Co robi

* **Zdrowie przeciwników:** pasek, liczba albo jedno i drugie nad głową trafionego wroga, a gdy tam brakuje miejsca, pod nogami. Znika po czterech sekundach.
* **Zdrowie bossów:** szeroki pasek z imieniem na górze ekranu, przez całą walkę. Śpiący i nieaktywni przeciwnicy nie mają paska.
* **Liczby obrażeń:** ile zdrowia naprawdę zabrało trafienie. Ciosy krytyczne są złote.
* **Obrażenia igły:** pod opisem w ekwipunku, na każdym poziomie ulepszenia: 5 / 9 / 13 / 17 / 21. Aktualna wartość jest jasna, reszta przygaszona.
* **Obrażenia narzędzi i umiejętności:** tak samo, dla pięciu poziomów Zestawu Rzemieślniczego, a przy umiejętnościach dla pięciu poziomów igły.

## Instalacja

Potrzebna jest gra na Windowsie. Najpierw ją zamknij.

**Wszystkie mody w jednym instalatorze (zalecane).** Pobierz [SilksongModsHub.exe](https://github.com/PikselYT/silksong-mods-hub/releases/latest/download/SilksongModsHub.exe), uruchom, zaznacz *Statystyki* i kliknij przycisk. Sam znajdzie grę w wersji Steam albo GOG.

**Tylko ten mod.** Pobierz `SilksongStats-setup-<wersja>.exe` z [najnowszego wydania](https://github.com/PikselYT/silksong-stats/releases/latest) i uruchom. Jeśli wolisz widzieć, co uruchamiasz, pobierz `SilksongStats-<wersja>.zip`, wypakuj i uruchom `Zainstaluj.bat`. To ten sam instalator jako zwykły skrypt.

Windows pokaże niebieskie okno, bo pliki nie mają płatnego podpisu: *Więcej informacji*, potem *Uruchom mimo to*.

## Aktualizacja

Otwórz wspólny instalator jeszcze raz. Pokaże, które mody mają nowszą wersję. Jeśli używasz osobnego instalatora, pobierz nową wersję i uruchom ją na starej. W obu przypadkach ustawienia zostają.

## Usuwanie

Odznacz *Statystyki* we wspólnym instalatorze albo uruchom `Odinstaluj.bat` z folderu `BepInEx\plugins\SilksongStats` w grze. Znikną też ustawienia moda. Mod nie podmienia plików gry.

## Ustawienia

W grze: **Mody > Statystyki** w menu głównym albo **Opcje > Mody > Statystyki**, także z menu pauzy. Zmiana działa od razu. Pierwsza opcja, **Cały mod**, wyłącza go bez odinstalowywania: gra zachowuje się wtedy tak, jakby moda nie było, a pozostałe ustawienia zostają zapamiętane.

![Ekran Statystyki w menu gry](strona/img/settings-pl.jpg)

Na tym zrzucie liczby obrażeń są włączone.

| Opcja | Wartości | Domyślnie |
|---|---|---|
| **Zdrowie przeciwników** | Wyłączone, Pasek, Liczba, Pasek i liczba | Pasek |
| **Zdrowie bossów** | Wyłączone, Pasek, Liczba, Pasek i liczba | Pasek |
| **Liczby obrażeń** | Wyłączone, Włączone | Wyłączone |
| **Obrażenia igły** | Wyłączone, Włączone | Włączone |
| **Obrażenia narzędzi i umiejętności** | Wyłączone, Włączone | Włączone |

Mod idzie za językiem gry: ma napisy we wszystkich jej językach, a po polsku działa razem ze [Spolszczeniem](https://github.com/PikselYT/silksong-po-polsku). Tłumaczenia korzystają ze słownictwa oficjalnych wersji, ale nie sprawdzili ich rodzimi użytkownicy, więc poprawki są mile widziane.

## Jak czytać liczby

Obrażenia w ekwipunku to wartość bazowa. Nie uwzględniają założonych narzędzi (np. Woltowego Włókna), trucizny ani odporności konkretnego przeciwnika. Pierwsza liczba dotyczy zawsze jednego trafienia. Umiejętności, które trafiają wiele razy, mają też sumę:

* „Cios (×5)” to obrażenia jednego trafienia i liczba trafień z jednego użycia, a „Łącznie” to ich suma. Liczba trafień jest zmierzona na stojącym przeciwniku, więc ruchliwy wróg dostanie mniej, a przedłużona Burza Nici da więcej.
* Runiczny Szał ma „Maks.”: dziewięć wybuchów pada w losowych miejscach, a w jednego przeciwnika trafiało w próbach od 4 do 6.
* Ostry Grot po głównym ciosie dokłada trzy słabsze, już wliczone w „Łącznie”.

Przy Woltowych Naczyniach i Zastawiaczu Sideł podany jest wybuch, a przy Żądlącym Odłamku trafienie samej pułapki.

Bez liczby są narzędzia, których obrażeń gra nie trzyma jednoznacznie: Konchotnij, Igielna Fiolka, Pchli Napar, Wędka, Paciorkowe Działo, Dzwon Ochronny, Szponiaste Zwierciadło i Szponiaste Zwierciadła.

Boss to przeciwnik, którego według dziennika łowcy wystarczy pokonać raz i który ma co najmniej 150 zdrowia. Pełne zdrowie to najwyższa wartość, jaką mod widział, odkąd przeciwnik się pojawił.

## Z innymi modami

Mod korzysta z BepInEx 5 i ma wspólną zakładkę *Mody* z innymi modami PikselYT. Istniejącego BepInEx nie rusza. Sprawdzony razem ze Spolszczeniem. Funkcje gry, które zmienia też inny mod, są wypisane w `Player.log`.

## Sprawdzone

31.12.2026, GOG 1.1.33502, BepInEx 5.4.23.6, Windows 11, razem ze Spolszczeniem. Obrażenia wszystkich 27 opisanych narzędzi i umiejętności porównano z tym, co gra przekazuje przeciwnikowi, na najwyższym poziomie Zestawu Rzemieślniczego i igły.

Nie sprawdzono: Steama, Linuksa, dłuższej gry i bossów z kilku części. Po klawiszu F3 ze Spolszczenia opis igły zmienia język dopiero po ponownym zaznaczeniu.

## Zgłaszanie błędów

Załóż [zgłoszenie](https://github.com/PikselYT/silksong-stats/issues) i podaj wersję gry oraz moda. Jeśli coś nie działa, dołącz `BepInEx\LogOutput.log` z folderu gry.

## Budowanie

Potrzebne są .NET SDK i gra z BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "folder gry"`. Strona jest w `strona/` jako zwykły HTML.

## Autorzy

* **PikselYT:** pomysł, decyzje o wyglądzie i działaniu, sprawdzanie w grze.
* **Claude (AI firmy Anthropic):** kod, napisy w grze i ich tłumaczenia, instalator, strona i automatyczne próby w grze.

## Licencja

Kod: [MIT](LICENSE). Inne składniki: [THIRD-PARTY-NOTICES](THIRD-PARTY-NOTICES.md). [Historia zmian](CHANGELOG.pl.md).

Projekt fanowski, niezwiązany z Team Cherry. Hollow Knight: Silksong i obrazy z gry należą do Team Cherry.
