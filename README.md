# System ewidencji wyposażenia i sprzętu IT w biurze

Program do prowadzenia ewidencji sprzętu IT w biurze. Pozwala sprawdzić, jaki sprzęt jest dostępny, komu został przydzielony i które urządzenia są w serwisie.

**Autor** — Vadym Maliarenko, nr albumu 73093

Wersja uczelniana indywidualnego projektu na przedmiot „Programowanie obiektowe”, trzeci semestr informatyki w WSIiZ.

## Technologie

- C# i .NET 10
- Windows Forms
- SQLite i pakiet `Microsoft.Data.Sqlite`. Repozytoria korzystają z parametryzowanych zapytań SQL.
- Git i GitHub

## Funkcje

- **Panel główny** — podsumowanie stanu wyposażenia, liczby pracowników, aktywnych przydziałów i zgłoszeń oraz lista pięciu najnowszych zgłoszeń.
- **Sprzęt** — dodawanie, edycja, usuwanie, wyszukiwanie i filtrowanie laptopów, monitorów i akcesoriów. Przy zapisie monitora można podać przekątną od 1 do 200 cali, także z częścią dziesiętną.
- **Pracownicy** — dodawanie, edycja, usuwanie, wyszukiwanie i filtrowanie danych pracowników.
- **Przydziały** — przydzielanie dostępnego sprzętu pracownikom, rejestrowanie zwrotów i przeglądanie historii.
- **Zgłoszenia serwisowe** — rejestrowanie usterek, rozpoczynanie napraw i zamykanie zgłoszeń.

## Wymagania

- Windows i .NET 10 SDK. Projekt ma platformę docelową `net10.0-windows`. [Instalacja .NET w systemie Windows](https://learn.microsoft.com/dotnet/core/install/windows)
- Do pracy w Visual Studio użyj wersji 2026 (18.0 lub nowszej) z pakietem roboczym „Programowanie aplikacji klasycznych dla platformy .NET”. [Zgodność wersji .NET SDK i Visual Studio](https://learn.microsoft.com/dotnet/core/porting/versioning-sdk-msbuild-vs)
- Dostęp do NuGet.org przy pierwszym pobieraniu zależności.

## Pobranie projektu

Otwórz gałąź `university` na GitHubie, wybierz **Code → Download ZIP** i rozpakuj pliki. [Repozytorium ITAssetManager, gałąź university](https://github.com/vmaliarenko/it-asset-manager/tree/university)

Jeśli używasz Gita, możesz pobrać tę gałąź w terminalu.

```powershell
git clone --branch university https://github.com/vmaliarenko/it-asset-manager.git
cd it-asset-manager
```

## Uruchomienie w Visual Studio

1. W Visual Studio wybierz **Otwórz projekt lub rozwiązanie** i wskaż plik `ITAssetManager.slnx`.
2. Poczekaj na przywrócenie pakietów NuGet, a następnie wybierz **Kompiluj → Kompiluj rozwiązanie**.
3. Ustaw `ITAssetManager` jako projekt startowy, jeśli trzeba, i uruchom go klawiszem **F5**.

## Uruchomienie z terminala

Uruchom poniższe polecenia w katalogu z plikiem `ITAssetManager.slnx`.

```powershell
dotnet restore .\ITAssetManager.slnx
dotnet build .\ITAssetManager.slnx --configuration Release --no-restore
dotnet run --project .\ITAssetManager\ITAssetManager.csproj --configuration Release --no-build
```

## Baza danych

Wersja uczelniana zapisuje dane w pliku `%LOCALAPPDATA%\ITAssetManager-University\itassetmanager.db`. Program tworzy pustą bazę przy pierwszym uruchomieniu, a później otwiera ten sam plik. Jeśli przygotowanie bazy się nie uda, program wyświetla komunikat o błędzie i kończy pracę. Na jednym koncie Windows może działać jedna kopia wersji uczelnianej, także wtedy, gdy konto jest zalogowane w kilku sesjach.

Baza ma cztery tabele. `Sprzet` i `Pracownicy` przechowują dane ewidencji. `Przydzialy` łączą sprzęt z pracownikiem, a `ZgloszeniaSerwisowe` zapisują usterki danego urządzenia. Klucze obce chronią historię przed usunięciem powiązanych rekordów. SQLite wymaga unikalnych numerów seryjnych i pozwala mieć najwyżej jeden aktywny przydział oraz jedno niezakończone zgłoszenie dla danego urządzenia.

Kod C# sprawdza wymagane pola, dodatnią pojemność pamięci RAM i zakres przekątnej monitora. Ograniczenia w nowej bazie sprawdzają też zakres przekątnej oraz format, poprawność i kolejność dat. Przy przydziale, zwrocie, utworzeniu i zamknięciu zgłoszenia program zapisuje rekord oraz ewentualną zmianę stanu sprzętu w jednej transakcji. Starszy plik bazy zachowuje reguły z chwili utworzenia.

## Programowanie obiektowe

- **Abstrakcja** — klasa abstrakcyjna `Sprzet` zawiera wspólne dane, takie jak nazwa i numer seryjny, oraz deklaruje metodę `PobierzOpis()`.
- **Dziedziczenie** — klasy `Laptop`, `Monitor` i `Akcesorium` dziedziczą po `Sprzet` i dodają własne właściwości, np. pamięć RAM lub przekątną.
- **Polimorfizm** — `SprzetView` wywołuje `PobierzOpis()` na obiektach typu `Sprzet`. Każdy rodzaj sprzętu zwraca własny opis.
- **Hermetyzacja** — właściwość `DataZwrotu` w klasie `Przydzial` ma prywatny setter. Metoda `ZarejestrujZwrot()` sprawdza datę przed jej zapisaniem i blokuje ponowny zwrot.

## Struktura projektu

W katalogu `ITAssetManager/` znajdują się

- `Models/` — klasy opisujące sprzęt, pracowników, przydziały i zgłoszenia.
- `Repositories/` — zapytania do bazy i zapis danych.
- `Data/` — tworzenie bazy i otwieranie połączeń z SQLite.
- `Forms/` i `Forms/Views/` — okna, formularze i widoki aplikacji WinForms.
- `Program.cs` — punkt wejścia aplikacji.
