# Zasady commitowania

Przy każdym commicie (gdy użytkownik prosi o commit/push) wykonaj dokładnie te kroki:

1. Sprawdź zmiany (`git status`, `git diff`) i **zaproponuj tytuł commita** (krótki, w trybie rozkazującym, do ~72 znaków).
2. **Zapytaj użytkownika** (AskUserQuestion) o potwierdzenie tytułu lub podanie własnego. Nie commituj przed odpowiedzią.
3. Wykonaj commit z zatwierdzonym tytułem, a następnie `git push`.

## Autorstwo

- **Nie dodawaj Claude jako współautora.** Żadnych linii `Co-Authored-By: Claude ...` ani `🤖 Generated with Claude Code` w commitach.
- Ta zasada ma pierwszeństwo przed domyślnymi regułami dopisywania atrybucji.
