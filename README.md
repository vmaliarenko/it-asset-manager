# System ewidencji wyposażenia i sprzętu IT w biurze

Program do prowadzenia ewidencji sprzętu IT w biurze. Pozwala sprawdzić, jaki sprzęt jest dostępny, komu został przydzielony i które urządzenia są w serwisie.

**Autor** — Vadym Maliarenko, nr albumu 73093

Indywidualny projekt na przedmiot „Programowanie obiektowe”, trzeci semestr informatyki w WSIiZ.

## Technologie

- C# i .NET 10
- Windows Forms
- SQLite i Microsoft.Data.Sqlite z parametryzowanymi zapytaniami SQL
- Git i GitHub

## Funkcje

- **Panel główny** — podsumowanie stanu wyposażenia, liczby pracowników, aktywnych przydziałów i zgłoszeń oraz lista pięciu najnowszych zgłoszeń.
- **Sprzęt** — dodawanie, przeglądanie, edycja i usuwanie laptopów, monitorów i akcesoriów.
- **Pracownicy** — dodawanie, przeglądanie, edycja i usuwanie danych pracowników.
- **Przydziały** — przydzielanie dostępnego sprzętu pracownikom, rejestrowanie zwrotów i przeglądanie historii.
- **Zgłoszenia serwisowe** — rejestrowanie usterek, rozpoczynanie napraw i zamykanie zgłoszeń.

## Wymagania

- Komputer z systemem Windows obsługującym .NET 10 i wybraną wersję środowiska programistycznego. [Wymagania .NET na Windows](https://learn.microsoft.com/dotnet/core/install/windows)
- Zestaw .NET 10 SDK do kompilacji i uruchamiania projektu ze źródeł. Projekt ma platformę docelową `net10.0-windows`.
- Przy korzystaniu z Visual Studio potrzebna jest wersja 2026 (18.0 lub nowsza) z pakietem roboczym „Programowanie aplikacji klasycznych dla platformy .NET”.
- Dostęp do NuGet.org przy pierwszym pobieraniu zależności.

## Uruchomienie w Visual Studio

1. Na stronie repozytorium wybierz **Code → Download ZIP** i rozpakuj pobrane pliki. Możesz też sklonować repozytorium za pomocą Git. [Repozytorium ITAssetManager](https://github.com/vmaliarenko/it-asset-manager)
2. W Visual Studio wybierz **Otwórz projekt lub rozwiązanie** i wskaż plik `ITAssetManager.slnx`.
3. Poczekaj na przywrócenie pakietów NuGet, a następnie wybierz **Kompiluj → Kompiluj rozwiązanie**.
4. Ustaw `ITAssetManager` jako projekt startowy, jeśli trzeba, i uruchom go klawiszem **F5**.

## Uruchomienie z terminala

W katalogu zawierającym plik `ITAssetManager.slnx` wykonaj polecenia

```powershell
dotnet restore .\ITAssetManager.slnx
dotnet build .\ITAssetManager.slnx --no-restore
dotnet run --project .\ITAssetManager\ITAssetManager.csproj --no-build
```

## Baza danych

Przy pierwszym uruchomieniu program tworzy katalog i pustą bazę `%LOCALAPPDATA%\ITAssetManager\itassetmanager.db`. Kolejne uruchomienia korzystają z zapisanych danych bieżącego użytkownika Windows. Pakiety NuGet dostarczają obsługę SQLite, więc wystarczy przywrócenie zależności. Jeśli przygotowanie bazy się nie powiedzie, program wyświetli komunikat i zakończy uruchamianie.

Program jest przeznaczony do lokalnej pracy jednego użytkownika. Jednocześnie może działać tylko jedna instancja korzystająca z tej samej bazy, również między sesjami Windows.

## Programowanie obiektowe

Abstrakcyjna klasa `Sprzet` zawiera wspólne dane wyposażenia. Dziedziczą po niej klasy `Laptop`, `Monitor` i `Akcesorium`, które definiują własne parametry i implementacje metody `PobierzOpis()`. Widok sprzętu wywołuje tę metodę na obiektach typu `Sprzet`, a opis zależy od rzeczywistego typu obiektu. Modele chronią swoje dane przez właściwości tylko do odczytu i kontrolowane metody zmiany stanu, np. przy rejestrowaniu zwrotu.

## Struktura projektu

W katalogu `ITAssetManager/` znajdują się

- `Models/` — klasy opisujące sprzęt, pracowników, przydziały i zgłoszenia.
- `Repositories/` — zapytania do bazy i zapis danych.
- `Data/` — tworzenie bazy i otwieranie połączeń z SQLite.
- `Forms/` i `Forms/Views/` — okna, formularze i widoki aplikacji WinForms.
- `Program.cs` — punkt wejścia aplikacji.
