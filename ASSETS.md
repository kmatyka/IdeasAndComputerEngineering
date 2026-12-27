# ASSETS – użyte zasoby i licencje

Lista wszystkich zasobów graficznych i dźwiękowych w projekcie: skąd pochodzą i na jakiej licencji.
Każdy nowy zasób z zewnątrz dopisujemy tutaj **w tym samym PR**, w którym trafia do projektu.

## Zasoby zewnętrzne

Na razie brak. Wszystko poniżej zrobiliśmy sami albo pochodzi z wbudowanych elementów Unity.

| Zasób | Ścieżka w projekcie | Autor / źródło | Licencja | Link |
|---|---|---|---|---|
| — | — | — | — | — |

## Zasoby własne (zespół)

| Zasób | Ścieżka w projekcie | Autor | Opis |
|---|---|---|---|
| Shader wody | `Assets/Features/Visuals/Shaders/Water.shader`, `WaterCommon.cginc` | Filip (E-1) | Fale Gerstnera, zmarszczki, odbicie nieba, odblask słońca, piana, cienie, mgła |
| Mapa normalnych wody | `Assets/Features/Visuals/Scripts/WaterNormalMap.cs` | Filip (E-1) | Generowana w kodzie przy starcie (suma sinusoid, bezszwowa) – nie jest plikiem w repo |
| Animacja światła | `Assets/Features/Visuals/Scripts/SunDrift.cs` | Filip (E-1) | Powolne zmiany jasności, barwy i kąta słońca |
| Materiał wody | `Assets/Features/Visuals/Materials/Water.mat` | Filip (E-1) | Ustawienia shadera wody |
| Materiał nieba | `Assets/Features/Visuals/Materials/Skybox.mat` | Filip (E-1) | Oparty na wbudowanym shaderze `Skybox/Procedural` |

## Elementy wbudowane w Unity

Shadery `Skybox/Procedural` i `Standard` są częścią Unity (licencja edytora Unity) i nie wymagają osobnego wpisu.
