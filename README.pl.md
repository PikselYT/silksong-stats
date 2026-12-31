# Statystyki

[English](README.md)

Mod do gry Hollow Knight: Silksong. Pokazuje liczby, które gra trzyma dla siebie. Tylko odczytuje dane: nie zmienia rozgrywki ani zapisów.

* **Zdrowie przeciwników:** pasek, liczba albo jedno i drugie nad głową trafionego wroga, a gdy tam brakuje miejsca, pod nogami. Znika po czterech sekundach.
* **Zdrowie bossów:** szeroki pasek z imieniem na górze ekranu, przez całą walkę. Śpiący i nieaktywni przeciwnicy nie mają paska.
* **Liczby obrażeń:** ile zdrowia naprawdę zabrało trafienie. Ciosy krytyczne są złote.
* **Obrażenia igły:** pod opisem w ekwipunku, na każdym poziomie ulepszenia: 5 / 9 / 13 / 17 / 21. Aktualna wartość jest jasna, reszta wygaszona.
* **Obrażenia narzędzi i umiejętności:** tak samo, dla pięciu poziomów ulepszenia torby, a przy umiejętnościach dla poziomów igły.

Mod idzie za językiem gry: ma napisy we wszystkich jej językach i po polsku, razem ze [spolszczeniem](https://github.com/PikselYT/silksong-po-polsku). Tłumaczenia korzystają ze słownictwa oficjalnych wersji, ale nie sprawdzili ich rodzimi użytkownicy, więc poprawki są mile widziane.

## Instalacja

1. Pobierz `SilksongStatystyki-setup-<wersja>.exe` i uruchom go przy zamkniętej grze. Sam znajdzie grę w wersji Steam albo GOG.
2. Windows pokaże niebieskie okno, bo plik nie ma płatnego podpisu: *Więcej informacji*, potem *Uruchom mimo to*.

Wolisz widzieć, co uruchamiasz? Pobierz `SilksongStatystyki-<wersja>.zip`, wypakuj i uruchom `Zainstaluj.bat`. To ten sam instalator jako zwykły skrypt.

Odinstalowanie: `Odinstaluj.bat` w folderze `BepInEx\plugins\SilksongStatystyki` w grze. Mod nie podmienia plików gry.

## Ustawienia

W grze: **Mody > Statystyki** w menu głównym albo **Opcje > Mody > Statystyki**, także z menu pauzy. Zmiana działa od razu.

| Opcja | Domyślnie |
|---|---|
| **Zdrowie przeciwników** | Pasek |
| **Zdrowie bossów** | Pasek |
| **Liczby obrażeń** | Wyłączone |
| **Obrażenia igły** | Włączone |
| **Obrażenia narzędzi i umiejętności** | Włączone |

Obrażenia w ekwipunku to wartość bazowa. Nie uwzględniają założonych dodatków (np. Woltowego Włókna), trucizny ani odporności
konkretnego przeciwnika. Liczba dotyczy zawsze jednego trafienia. Umiejętności, które trafiają wiele razy, mają też sumę:

* „Cios (×5)” to obrażenia jednego trafienia i liczba trafień z jednego użycia, a „Łącznie” to ich suma. Liczba trafień jest zmierzona
  na stojącym przeciwniku, więc ruchliwy wróg dostanie mniej, a przedłużona Burza Nici da więcej.
* Runiczny Szał ma „Maks.”: dziewięć wybuchów pada w losowych miejscach, a w jednego przeciwnika trafiało w próbach od 4 do 6.
* Ostry Grot po głównym ciosie dokłada trzy słabsze, już wliczone w „Łącznie”.

Przy Woltowych Naczyniach i Zastawiaczu Sideł podany jest wybuch, a przy Żądlącym Odłamku trafienie samej pułapki.

Bez liczby są narzędzia, których obrażeń gra nie trzyma jednoznacznie: Konchotnij, Igielna Fiolka, Pchli Napar, Wędka,
Paciorkowe Działo, Dzwon Ochronny i oba Szponiaste Zwierciadła.

Boss to przeciwnik, którego według dziennika łowcy wystarczy pokonać raz i który ma co najmniej 150 zdrowia. Pełne zdrowie to najwyższa wartość, jaką mod widział od pierwszego trafienia.

## Z innymi modami

Działa obok innych modów na BepInEx 5. Funkcje gry, które zmienia też inny mod, są wypisane w `Player.log`.

## Sprawdzone

31.12.2026, GOG 1.1.33502, BepInEx 5.4.23.6, Windows 11, razem ze spolszczeniem. Obrażenia wszystkich 27 opisanych narzędzi
i umiejętności porównano z tym, co gra przekazuje przeciwnikowi, na najwyższym poziomie torby i igły. Nie sprawdzono: Steama, Linuksa, dłuższej gry
i bossów z kilku części. Po klawiszu F3 ze spolszczenia opis igły zmienia język dopiero po ponownym zaznaczeniu.

## Budowanie

Potrzebne są .NET SDK i gra z BepInEx 5: `powershell -ExecutionPolicy Bypass -File build.ps1 -GameDir "folder gry"`.
