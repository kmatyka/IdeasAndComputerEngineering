# ZADANIA – Gra w statki 3D (Unity)

Projekt zespołowy na studia. Termin oddania całości: **24.01.2027 (niedziela)**.
Zasada: każda osoba robi **1 pull request tygodniowo** (plus review cudzego PR-a).

---

## INSTRUKCJA DLA CLAUDE'A (przeczytaj to najpierw)

Ten plik to tablica zadań zespołu. Gdy ktoś pisze coś w stylu „co jest do zrobienia", „jakie mam następne zadanie", „co dalej", „co ma Filip" albo „co czeka na weryfikację", postępuj według poniższych zasad.

### 1. Ustal, o kogo chodzi
- Osoby: **Adi, Brajan, Matthew, Filip, Kamil**.
- Jeśli ktoś mówi „jestem X" albo „jako X", to pytanie dotyczy X.
- Jeśli pyta o kogoś innego („jakie zadanie ma Filip"), odpowiedz o tej osobie. Wszyscy mogą pytać o wszystkich.
- Jeśli nie wiadomo, kto pyta i o kogo chodzi, zapytaj jednym zdaniem: „O kogo chodzi: Adi, Brajan, Matthew, Filip czy Kamil?"

### 2. Wybierz „następne zadanie" danej osoby
1. Weź zadania tej osoby w kolejności numerów (np. A-1, A-2, …).
2. Następne zadanie to pierwsze z statusem `w trakcie`, a jeśli takiego nie ma, pierwsze ze statusem `do zrobienia`.
3. Pomiń zadania o statusie `do weryfikacji` i `zrobione`.
4. Sprawdź pole **Zależności**. Jeśli zależne zadanie nie ma jeszcze statusu `do weryfikacji` lub `zrobione`, powiedz o tym wprost. Podaj też, co można zrobić na atrapie (pole **Atrapa**), żeby osoba nie stała w miejscu.
5. Jeśli wszystkie zadania osoby są `do weryfikacji` lub `zrobione`, napisz, że nie ma już zadań do wykonania, i wymień, co czeka na review.

### 3. Format odpowiedzi
Odpowiedz krótko, w tej kolejności:
- **Zadanie:** numer i tytuł
- **Termin:** data końca tygodnia
- **Branch:** nazwa brancha
- **Co zrobić:** zakres (z pola Zakres)
- **Gotowe, gdy:** kryteria (z pola Gotowe gdy)
- **Uwagi:** zależności, atrapa, priorytet (tylko jeśli są)

### 4. Zmiana statusów
Statusy: `do zrobienia` → `w trakcie` → `do weryfikacji` → `zrobione`.

- Gdy osoba mówi, że zaczyna zadanie: ustaw `w trakcie`.
- **Gdy osoba mówi, że zadanie jest wykonane** („zrobione", „skończyłem", „PR otwarty"): ustaw **`do weryfikacji`**. Wpisz w polu **PR / data** link do PR-a (jeśli podany) i dzisiejszą datę. Potem od razu podaj, które zadanie jest następne dla tej osoby.
- Status `zrobione` ustawiasz **tylko** wtedy, gdy Kamil (koordynator) napisze, że zatwierdza i zmergował PR („zatwierdzam B-2", „B-2 zmergowane"). Nikt inny nie może ustawić `zrobione`.
- Jeśli recenzent odrzuci PR, ustaw z powrotem `w trakcie` i dopisz w polu **Uwagi z review**, co poprawić.
- Zmieniaj tylko pole **Status**, **PR / data** i **Uwagi z review**. Nie przepisuj reszty zadań.
- Jeśli masz dostęp do pliku (np. Claude Code w repozytorium), edytuj go bezpośrednio. Jeśli go nie masz, wypisz gotowy, zmieniony blok zadania do wklejenia i powiedz, że trzeba go wkleić do pliku.

### 5. Pytania koordynatora (Kamil)
- „Co czeka na weryfikację?" → wypisz wszystkie zadania o statusie `do weryfikacji` razem z recenzentem z tabeli review.
- „Postęp zespołu" → tabela: osoba × zadania ze statusami, zaległości oznacz tak: ⚠ (termin minął, a status inny niż `do weryfikacji` lub `zrobione`).
- „Kto jest zablokowany?" → wypisz zadania, których zależności nie są spełnione.

### 6. Czego nie robić
- Nie wymyślaj zadań spoza pliku. Jeśli ktoś prosi o nowe zadanie, zaproponuj dopisanie go i zapytaj Kamila.
- Nie zmieniaj statusu cudzego zadania bez wyraźnej prośby.

---

## ZESPÓŁ

| Osoba | Rola | Obszar | Kto robi review jej PR-ów |
|---|---|---|---|
| Adi | A – Logika gry | `Features/Core/` | Brajan |
| Brajan | B – Plansza i sterowanie | `Features/Board/` | Matthew |
| Matthew | C – AI przeciwnika | `Features/AI/` | Kamil |
| Kamil | D – UI + koordynator | `Features/UI/`, repo | Filip |
| Filip | E – Grafika, dźwięk, build | `Features/Visuals/`, `Features/Audio/` | Adi |

Koordynator (Kamil) pilnuje repozytorium, README, ochrony `main` i tego, żeby `main` zawsze się budował.

## TERMINY

| Tydzień | Do kiedy (niedziela) | Uwaga |
|---|---|---|
| 1 | 27.12.2026 | tydzień świąteczny, zadania lżejsze |
| 2 | 03.01.2027 | tydzień noworoczny, zadania lżejsze |
| 3 | 10.01.2027 | |
| 4 | 17.01.2027 | |
| 5 | 24.01.2027 | **termin końcowy**: poprawki, build, prezentacja |

## ZASADY PR

- Branche: `feature/<osoba>-<opis>`, np. `feature/adi-model-danych`. `main` jest chroniony.
- Jeden PR na zadanie. Opis PR: co zrobiono, jak przetestować, zrzut ekranu (jeśli widać zmianę).
- Scen (`.unity`) i prefabów nie edytujecie równocześnie. Każdy robi swoje prefaby w swoim folderze i dodaje do sceny pojedynczo.
- Duże assety (modele, tekstury, audio) idą przez Git LFS.
- Przed mergem: review jednej osoby z tabeli powyżej. Status `zrobione` po merge ustawia Kamil.
- Status zadania zmieniaj w tym samym PR co zadanie. Każdy edytuje tylko swoją sekcję tego pliku, żeby nie było konfliktów.

## KONTRAKTY MIĘDZY CZĘŚCIAMI (ustalone od początku)

Logikę gry (czyste klasy C#) oddzielamy od widoku (MonoBehaviour). Dzięki temu każdy pracuje równolegle.

- `Coord` (kolumna 0–9, wiersz 0–9)
- `Orientation { Horizontal, Vertical }`
- `ShotResult { Miss, Hit, Sunk, AlreadyShot }`
- `IBoard`: `TryPlaceShip(...)`, `Shoot(Coord)`, `AllShipsSunk`, `GetCellState(Coord)`
- `IShotStrategy`: `Coord NextShot(IBoardView widokPlanszyWroga)`
- `GameState { Setup, PlayerTurn, EnemyTurn, GameOver }`
- Flota: 5 statków o długościach **5, 4, 3, 3, 2**, plansza **10×10**

Adi publikuje te interfejsy jako **Draft PR do 22.12**, żeby reszta mogła od nich zacząć.

---

# ZADANIA

Statusy: `do zrobienia` · `w trakcie` · `do weryfikacji` · `zrobione`

---

## ADI (A – Logika gry)

### A-1 · Model danych planszy i statków
- **Osoba:** Adi
- **Tydzień:** 1 (do 27.12.2026)
- **Status:** do zrobienia
- **Branch:** feature/adi-model-danych
- **Zależności:** brak
- **Atrapa:** nie dotyczy
- **Zakres:** Klasy `Coord`, `Cell`, `Ship` (długość, pozycje, trafienia, `IsSunk`) i `Board` 10×10. Metoda `TryPlaceShip(ship, start, orientation)` z walidacją (poza planszą, nachodzenie statków). Interfejsy z sekcji „Kontrakty" jako **Draft PR do 22.12** (priorytet, reszta na nich czeka). Testy jednostkowe EditMode.
- **Gotowe gdy:** Nie da się postawić statku poza planszą ani na innym statku. Testy przechodzą. Interfejsy są dostępne dla reszty zespołu.
- **PR / data:** —
- **Uwagi z review:** —

### A-2 · Strzał i wynik
- **Osoba:** Adi
- **Tydzień:** 2 (do 03.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/adi-strzal
- **Zależności:** A-1
- **Atrapa:** nie dotyczy
- **Zakres:** `Board.Shoot(Coord)` zwracające `ShotResult` (Miss, Hit, Sunk, AlreadyShot). Rozpoznawanie zatopienia statku, `AllShipsSunk`. Udostępnienie widoku planszy dla AI (`IBoardView`: tylko ostrzelane pola, bez położenia nietrafionych statków). Testy.
- **Gotowe gdy:** Strzał w puste pole daje Miss, w statek Hit, w ostatnie pole statku Sunk, powtórny strzał AlreadyShot. Po zatopieniu wszystkich statków `AllShipsSunk` zwraca true.
- **PR / data:** —
- **Uwagi z review:** —

### A-3 · Maszyna stanów gry
- **Osoba:** Adi
- **Tydzień:** 3 (do 10.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/adi-maszyna-stanow
- **Zależności:** A-2
- **Atrapa:** nie dotyczy
- **Zakres:** `GameManager` (logika w czystym C# plus cienki MonoBehaviour) ze stanami Setup → PlayerTurn → EnemyTurn → GameOver. Zdarzenia: `OnShotFired`, `OnTurnChanged`, `OnGameOver`, `OnShipSunk`. Zasada: trafienie nie daje dodatkowego ruchu (ustalcie wspólnie, wpiszcie w README).
- **Gotowe gdy:** Stany zmieniają się poprawnie, a pozostałe moduły mogą podpiąć się pod zdarzenia. Testy przejść między stanami.
- **PR / data:** —
- **Uwagi z review:** —

### A-4 · Integracja pętli gry end-to-end
- **Osoba:** Adi
- **Tydzień:** 4 (do 17.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/adi-integracja
- **Zależności:** A-3, B-3, C-4, D-2
- **Atrapa:** jeśli część nie jest gotowa, użyj prostych zamienników (np. losowy strzał AI z C-1)
- **Zakres:** Spięcie `Game.unity`: GameManager z planszami (B), AI (C) i HUD (D). Cała partia gracz vs AI od ustawienia statków po ekran końca. Lista znalezionych błędów jako issues.
- **Gotowe gdy:** Da się rozegrać pełną partię od menu do wygranej lub przegranej bez błędów w konsoli.
- **PR / data:** —
- **Uwagi z review:** —

### A-5 · Zapis statystyk i poprawki logiki
- **Osoba:** Adi
- **Tydzień:** 5 (do 24.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/adi-statystyki
- **Zależności:** A-4
- **Atrapa:** nie dotyczy
- **Zakres:** Zapis statystyk do JSON (liczba gier, wygrane/porażki, liczba strzałów, celność). Odczyt na ekranie końca gry (we współpracy z Kamilem). Naprawa błędów logiki i testy regresyjne.
- **Gotowe gdy:** Statystyki zapisują się i wczytują po restarcie gry. Wszystkie testy przechodzą.
- **PR / data:** —
- **Uwagi z review:** —

---

## BRAJAN (B – Plansza i sterowanie)

### B-1 · Siatka 10×10 i podświetlanie pola
- **Osoba:** Brajan
- **Tydzień:** 1 (do 27.12.2026)
- **Status:** do zrobienia
- **Branch:** feature/brajan-siatka
- **Zależności:** brak
- **Atrapa:** nie dotyczy (używa własnych współrzędnych, `Coord` dopina po Draft PR Adiego)
- **Zakres:** Generator planszy 10×10 z prefabu pola. Dwie plansze (gracza i wroga) jako osobne obiekty. Przeliczanie współrzędne ↔ pozycja w świecie. Raycast myszy i podświetlanie pola pod kursorem.
- **Gotowe gdy:** Po najechaniu na pole podświetla się dokładnie to pole, na obu planszach.
- **PR / data:** —
- **Uwagi z review:** —

### B-2 · Ustawianie statków
- **Osoba:** Brajan
- **Tydzień:** 2 (do 03.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/brajan-ustawianie-statkow
- **Zależności:** A-1, B-1
- **Atrapa:** statki jako zwykłe sześciany (modele statków robi Filip w E-2)
- **Zakres:** Przeciąganie statków na planszę gracza, obrót klawiszem R, podgląd (zielony = można, czerwony = nie można). Walidacja przez `TryPlaceShip`. Zdejmowanie i przestawianie postawionego statku. Zdarzenie „wszystkie statki ustawione".
- **Gotowe gdy:** Da się ustawić całą flotę 5 statków, a niedozwolone ustawienia są blokowane.
- **PR / data:** —
- **Uwagi z review:** —

### B-3 · Strzelanie gracza i znaczniki
- **Osoba:** Brajan
- **Tydzień:** 3 (do 10.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/brajan-strzelanie
- **Zależności:** A-2, B-2
- **Atrapa:** znaczniki jako zwykłe kule (biała = pudło, czerwona = trafienie)
- **Zakres:** Kliknięcie w pole planszy wroga w stanie PlayerTurn wywołuje `Shoot`. Znaczniki Miss/Hit na planszy. Blokada kliknięć poza turą gracza i w już ostrzelane pola.
- **Gotowe gdy:** Gracz strzela tylko w swojej turze, a wynik widać na planszy.
- **PR / data:** —
- **Uwagi z review:** —

### B-4 · Widok: ukrywanie statków wroga i kamera
- **Osoba:** Brajan
- **Tydzień:** 4 (do 17.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/brajan-widok-kamera
- **Zależności:** B-3, E-1
- **Atrapa:** domyślna kamera ze sceny
- **Zakres:** Statki wroga niewidoczne, odsłaniane dopiero po zatopieniu. Układ dwóch plansz (obok siebie lub z przełączaniem kamery). Płynne przejście kamery przy zmianie tury.
- **Gotowe gdy:** Gracz nie widzi niezatopionych statków wroga. Obie plansze są czytelne na ekranie.
- **PR / data:** —
- **Uwagi z review:** —

### B-5 · Poprawki sterowania i UX
- **Osoba:** Brajan
- **Tydzień:** 5 (do 24.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/brajan-poprawki
- **Zależności:** B-4
- **Atrapa:** nie dotyczy
- **Zakres:** Przycisk „Losuj" do ustawienia floty gracza (korzysta z `FleetPlacer` Matthewa z C-3). Podpowiedzi na ekranie (np. „R – obrót"). Test na różnych rozdzielczościach. Naprawa błędów zgłoszonych w issues.
- **Gotowe gdy:** Sterowanie jest zrozumiałe bez instrukcji, a wszystkie błędy sterowania z issues są zamknięte.
- **PR / data:** —
- **Uwagi z review:** —

---

## MATTHEW (C – AI przeciwnika)

### C-1 · Interfejs strategii i losowy strzelec
- **Osoba:** Matthew
- **Tydzień:** 1 (do 27.12.2026)
- **Status:** do zrobienia
- **Branch:** feature/matthew-losowy-strzelec
- **Zależności:** brak (interfejsy z Draft PR Adiego do 22.12)
- **Atrapa:** własna prosta atrapa `IBoardView` do testów
- **Zakres:** `IShotStrategy` i `RandomStrategy` (losuje pole, którego jeszcze nie ostrzelano). Testy na atrapie planszy.
- **Gotowe gdy:** Strategia nigdy nie strzela dwa razy w to samo pole i potrafi ostrzelać całą planszę.
- **PR / data:** —
- **Uwagi z review:** —

### C-2 · Strategia „poluj i dobijaj"
- **Osoba:** Matthew
- **Tydzień:** 2 (do 03.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/matthew-hunt-target
- **Zależności:** C-1, A-2 (widok planszy)
- **Atrapa:** atrapa `IBoardView` z C-1
- **Zakres:** `HuntTargetStrategy`: po trafieniu sprawdza sąsiednie pola, ustala kierunek statku i dobija go do zatopienia, potem wraca do trybu polowania. Testy na przykładowych układach.
- **Gotowe gdy:** Po trafieniu AI kończy statek w kilku strzałach, a nie rozrzuca strzałów losowo.
- **PR / data:** —
- **Uwagi z review:** —

### C-3 · Losowe rozstawienie floty
- **Osoba:** Matthew
- **Tydzień:** 3 (do 10.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/matthew-rozstawienie-floty
- **Zależności:** A-1
- **Atrapa:** nie dotyczy
- **Zakres:** `FleetPlacer`: losowe, poprawne rozstawienie 5 statków przez `TryPlaceShip` (bez nachodzenia, w granicach planszy). Metoda wielokrotnego użytku, bo korzysta z niej też przycisk „Losuj" gracza (B-5).
- **Gotowe gdy:** 1000 kolejnych losowań daje poprawne układy bez błędów.
- **PR / data:** —
- **Uwagi z review:** —

### C-4 · Poziomy trudności i gracz AI
- **Osoba:** Matthew
- **Tydzień:** 4 (do 17.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/matthew-poziomy-trudnosci
- **Zależności:** C-2, C-3, A-3
- **Atrapa:** nie dotyczy
- **Zakres:** Trzy poziomy: Łatwy (losowo), Średni (poluj i dobijaj), Trudny (poluj i dobijaj plus strzały co drugie pole lub rozkład prawdopodobieństwa). `AIPlayer` reaguje na zmianę tury z opóźnieniem 0,5–1 s. Wybór poziomu z ustawień (D-4).
- **Gotowe gdy:** AI sam wykonuje ruchy w turze wroga, a poziom trudności da się zmienić.
- **PR / data:** —
- **Uwagi z review:** —

### C-5 · Balans i testy AI
- **Osoba:** Matthew
- **Tydzień:** 5 (do 24.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/matthew-balans-ai
- **Zależności:** C-4
- **Atrapa:** nie dotyczy
- **Zakres:** Symulacja N partii AI kontra AI (średnia liczba strzałów dla każdego poziomu). Dostrojenie poziomów. Sekcja „AI" w README: opis strategii i wyniki symulacji (przyda się w prezentacji).
- **Gotowe gdy:** Poziomy wyraźnie różnią się skutecznością, a wyniki są opisane w README.
- **PR / data:** —
- **Uwagi z review:** —

---

## KAMIL (D – UI + koordynator)

### D-1 · Repozytorium, zasady zespołu i menu główne
- **Osoba:** Kamil
- **Tydzień:** 1 (do 27.12.2026)
- **Status:** do zrobienia
- **Branch:** feature/kamil-repo-i-menu
- **Zależności:** brak
- **Atrapa:** nie dotyczy
- **Zakres:** **Priorytet (do 22.12), bo reszta zespołu czeka:** repo na GitHubie, `.gitignore` dla Unity, Git LFS, ustawienia Force Text i Visible Meta Files, struktura folderów z sekcji „Zespół", ochrona `main`, szablon PR, tablica GitHub Projects, README z zasadami. Potem scena `Menu.unity` z przyciskami Graj, Ustawienia, Wyjście i przejściem do `Game.unity`. Ten plik (`ZADANIA.md`) trafia do głównego folderu repo.
- **Gotowe gdy:** Wszyscy mogą sklonować repo i otworzyć projekt w tej samej wersji Unity bez błędów. Menu uruchamia scenę gry.
- **PR / data:** —
- **Uwagi z review:** —

### D-2 · HUD i panel ustawiania floty
- **Osoba:** Kamil
- **Tydzień:** 2 (do 03.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/kamil-hud
- **Zależności:** D-1
- **Atrapa:** dane statków wpisane na sztywno (do czasu A-3)
- **Zakres:** HUD w grze: wskaźnik tury, lista statków z oznaczeniem zatopionych, licznik strzałów. Panel ekranu ustawiania statków: lista floty, przyciski „Gotowe" i „Losuj" (podpięcie „Losuj" w B-5).
- **Gotowe gdy:** HUD czytelnie pokazuje, czyja jest tura i które statki przetrwały.
- **PR / data:** —
- **Uwagi z review:** —

### D-3 · Pauza i ekran końca gry
- **Osoba:** Kamil
- **Tydzień:** 3 (do 10.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/kamil-pauza-koniec-gry
- **Zależności:** D-2, A-3 (zdarzenie `OnGameOver`)
- **Atrapa:** przycisk testowy wywołujący ekran końca
- **Zakres:** Pauza pod Esc (wznów, menu). Ekran końca gry: wygrana/przegrana, podsumowanie, „Zagraj ponownie" i „Menu".
- **Gotowe gdy:** Pauza zatrzymuje grę, a ekran końca pojawia się po zatopieniu ostatniego statku.
- **PR / data:** —
- **Uwagi z review:** —

### D-4 · Ustawienia
- **Osoba:** Kamil
- **Tydzień:** 4 (do 17.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/kamil-ustawienia
- **Zależności:** D-1, E-4 (AudioManager)
- **Atrapa:** suwaki bez podpiętego dźwięku
- **Zakres:** Suwaki głośności (muzyka, efekty), wybór poziomu trudności (podpięcie do C-4), zapis w `PlayerPrefs`.
- **Gotowe gdy:** Ustawienia zostają po restarcie gry i faktycznie wpływają na dźwięk oraz AI.
- **PR / data:** —
- **Uwagi z review:** —

### D-5 · Dopracowanie UI i końcowa koordynacja
- **Osoba:** Kamil
- **Tydzień:** 5 (do 24.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/kamil-finalizacja
- **Zależności:** D-4
- **Atrapa:** nie dotyczy
- **Zakres:** Spójny wygląd UI (czcionki, kolory, proste animacje). Playtest całego zespołu, lista błędów w issues, README z instrukcją uruchomienia, plan prezentacji. Zatwierdzenie finalnego buildu od Filipa.
- **Gotowe gdy:** README opisuje instalację i sterowanie, a `main` buduje się bez błędów.
- **PR / data:** —
- **Uwagi z review:** —

---

## FILIP (E – Grafika, dźwięk, build)

### E-1 · Woda, oświetlenie i kamera
- **Osoba:** Filip
- **Tydzień:** 1 (do 27.12.2026)
- **Status:** do weryfikacji
- **Branch:** feature/filip-woda-kamera
- **Zależności:** D-1 (repo)
- **Atrapa:** nie dotyczy
- **Zakres:** `Game.unity`: morze (płaszczyzna z materiałem wody lub prostym shaderem), oświetlenie, skybox, kamera nad planszami. Plik `ASSETS.md` z listą użytych zewnętrznych assetów i ich licencjami.
- **Gotowe gdy:** Scena wygląda jak morze, a kamera dobrze pokazuje obie plansze.
- **PR / data:** [#3](https://github.com/kmatyka/IdeasAndComputerEngineering/pull/3) / 21.12.2026, poprawki 27.12.2026
- **Uwagi z review:** Adi (27.12): zrzut ekranu z menu zamykał niezapisaną scenę bez pytania. Poprawione: pytanie o zapis przed zrzutem (Anuluj = nic się nie dzieje), po zrzucie powrót do poprzednich scen.

### E-2 · Modele statków
- **Osoba:** Filip
- **Tydzień:** 2 (do 03.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/filip-modele-statkow
- **Zależności:** E-1
- **Atrapa:** nie dotyczy
- **Zakres:** Pięć prefabów statków (długości 5, 4, 3, 3, 2) w skali pola siatki, z punktem obrotu na początku statku i colliderem. Darmowe assety lub model z prymitywów/ProBuilder. Wpis w `ASSETS.md`.
- **Gotowe gdy:** Każdy statek dokładnie pokrywa odpowiednią liczbę pól i da się go obrócić o 90°.
- **PR / data:** —
- **Uwagi z review:** —

### E-3 · Efekty: plusk, wybuch, zatopienie
- **Osoba:** Filip
- **Tydzień:** 3 (do 10.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/filip-efekty
- **Zależności:** E-1
- **Atrapa:** nie dotyczy
- **Zakres:** Prefaby efektów cząsteczkowych: plusk (pudło), wybuch i ogień (trafienie), dym i zanurzanie (zatopienie). Wspólna metoda `Play(Vector3 pozycja)`, żeby Brajan mógł je wywołać.
- **Gotowe gdy:** Każdy efekt da się odpalić w wybranym miejscu planszy i sam znika po zakończeniu.
- **PR / data:** —
- **Uwagi z review:** —

### E-4 · Dźwięki i muzyka
- **Osoba:** Filip
- **Tydzień:** 4 (do 17.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/filip-audio
- **Zależności:** E-3
- **Atrapa:** nie dotyczy
- **Zakres:** `AudioManager`: dźwięki (plusk, wybuch, zatopienie, kliknięcie UI), muzyka w menu i w grze. Oddzielne głośności muzyki i efektów (pod suwaki Kamila w D-4). Wpis licencji w `ASSETS.md`.
- **Gotowe gdy:** Wszystkie zdarzenia gry mają dźwięk, a głośności da się ustawić osobno.
- **PR / data:** —
- **Uwagi z review:** —

### E-5 · Polish i build końcowy
- **Osoba:** Filip
- **Tydzień:** 5 (do 24.01.2027)
- **Status:** do zrobienia
- **Branch:** feature/filip-build
- **Zależności:** E-4, A-4
- **Atrapa:** nie dotyczy
- **Zakres:** Poprawki wizualne i wydajności. Build na Windows (.exe) dodany w Releases na GitHubie. Test builda na innym komputerze niż własny. Zrzuty ekranu i krótkie nagranie do prezentacji. Uzupełnienie `ASSETS.md`.
- **Gotowe gdy:** Build uruchamia się na czystym komputerze i da się nim rozegrać pełną partię.
- **PR / data:** —
- **Uwagi z review:** —

---

## BONUS (jeśli zostanie czas, poza kolejką zadań)

Tych pozycji Claude nie podaje jako „następne zadanie". Dopiero po ustaleniu z Kamilem dopisuje się je jako zadania.

- Tryb dla dwóch osób na jednym komputerze (hot-seat).
- Ekran z tabelą najlepszych wyników.
- Animacja kamery po zatopieniu statku.

---

## JAK Z TEGO KORZYSTAĆ

1. Wrzućcie `ZADANIA.md` do głównego folderu repozytorium (to robi Kamil w D-1).
2. W Claude Code otwórzcie repozytorium i dodajcie do pliku `CLAUDE.md` linię: *„Gdy ktoś pyta o zadania, postępuj według instrukcji z ZADANIA.md."* Można też dodać ten plik do Projektu w Claude jako wiedzę.
3. Pytajcie np.:
   - „Jestem Filip, co jest do zrobienia?"
   - „Jakie następne zadanie ma Brajan?"
   - „Skończyłem B-2, PR: <link>" → Claude ustawi `do weryfikacji`.
   - (Kamil) „Co czeka na weryfikację?", „Postęp zespołu", „Zatwierdzam B-2".
