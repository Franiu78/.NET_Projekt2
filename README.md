# Projekt 2 - Pogodynka (.NET 8)

Prosty projekt laboratoryjny z przedmiotu Platformy Programistyczne.

Aplikacja pobiera dane pogodowe z OpenWeather API, zapisuje je do bazy SQLite i udostepnia:
- wersje konsolowa (zadanie 1 i 2),
- wersje okienkowa MAUI (zadanie 3).

## Struktura projektu

- `src/Lab2.Core` - wspolna logika
  - modele do deserializacji,
  - klient OpenWeather API,
  - EF Core + SQLite (`WeatherDbContext`),
  - repozytorium zapisu/odczytu.
- `src/Lab2.Backend` - aplikacja konsolowa
  - pobieranie danych,
  - zapis do bazy,
  - odczyt historii.
- `src/Gui` - aplikacja MAUI (MacCatalyst)
  - GUI z 4 sekcjami:
    1) pobieranie i zapis,
    2) aktualny wynik,
    3) lista miast w bazie,
    4) lista wyszukiwan z filtrem po miescie.

## Wymagania

- .NET SDK 8.x (w projekcie ustawione w `global.json`)
- MAUI workload
- Xcode (na macOS) dla MacCatalyst

## Jak uruchomic - konsola

Z katalogu glownego projektu:

```bash
dotnet run --project src/Lab2.Backend
```

## Jak uruchomic - GUI (MAUI)

Z katalogu glownego projektu:

```bash
dotnet build -t:Run -f net8.0-maccatalyst -p:RuntimeIdentifier=maccatalyst-x64 src/Gui/Gui.csproj
```

Dla Apple Silicon (M1/M2/M3) zamiast `maccatalyst-x64` uzyj `maccatalyst-arm64`.

## Baza danych

- Typ bazy: SQLite
- Baza jest tworzona automatycznie przy starcie aplikacji.
- Dane sa wspolne dla konsoli i GUI (obie aplikacje korzystaja z tej samej logiki z `Lab2.Core`).

## Co robi aplikacja

1. Pobiera pogode dla podanego miasta z OpenWeather API.
2. Deserializuje JSON do klas C#.
3. Zapisuje pomiar do bazy (z relacja miasto -> wiele pomiarow).
4. Pozwala przegladac historie i filtrowac wyniki po miescie.
