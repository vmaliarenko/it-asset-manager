using ITAssetManager.Models;
using Microsoft.Data.Sqlite;
using Monitor = ITAssetManager.Models.Monitor;

namespace ITAssetManager.Data
{
    public sealed class DatabaseManager
    {
        // Stały format pozwala porównywać daty w SQLite jako tekst
        internal const string FormatDaty = "yyyy-MM-dd'T'HH:mm:ss.fffffff";
        // SQLite sprawdza datę do sekund, a wzorzec sprawdza ułamek sekundy
        private const string WzorzecDaty =
            "[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-2][0-9]:[0-5][0-9]:[0-5][0-9].[0-9][0-9][0-9][0-9][0-9][0-9][0-9]";
        private const string MinimalnaData = "0001-01-01T00:00:00.0000000";

        private readonly string sciezkaBazy;
        private readonly string ciagPolaczenia;

        public DatabaseManager()
            : this(PobierzDomyslnaSciezke())
        {
        }

        internal DatabaseManager(string sciezkaBazy)
        {
            this.sciezkaBazy = Path.GetFullPath(sciezkaBazy);
            ciagPolaczenia = new SqliteConnectionStringBuilder
            {
                DataSource = this.sciezkaBazy,
                ForeignKeys = true
            }.ToString();
        }

        public SqliteConnection OtworzPolaczenie()
        {
            var polaczenie = new SqliteConnection(ciagPolaczenia);
            try
            {
                polaczenie.Open();
                return polaczenie;
            }
            catch
            {
                polaczenie.Dispose();
                throw;
            }
        }

        public void Inicjalizuj()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(sciezkaBazy)!);

            using var polaczenie = OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.Transaction = transakcja;
            polecenie.CommandText = $"""
                CREATE TABLE IF NOT EXISTS Sprzet (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    Nazwa TEXT NOT NULL CHECK (length(trim(Nazwa)) > 0),
                    NumerSeryjny TEXT NOT NULL UNIQUE CHECK (length(trim(NumerSeryjny)) > 0),
                    Typ TEXT NOT NULL CHECK (Typ IN ('Laptop', 'Monitor', 'Akcesorium')),
                    Status INTEGER NOT NULL CHECK (Status IN (
                        {(int)StatusSprzetu.Dostepny}, {(int)StatusSprzetu.Przydzielony}, {(int)StatusSprzetu.WSerwisie}
                    )),
                    Procesor TEXT,
                    RamGB INTEGER,
                    Przekatna REAL,
                    Rodzaj TEXT,
                    CHECK (
                        (Typ = 'Laptop' AND Procesor IS NOT NULL AND length(trim(Procesor)) > 0
                            AND RamGB IS NOT NULL AND RamGB BETWEEN 1 AND {int.MaxValue}
                            AND Przekatna IS NULL AND Rodzaj IS NULL)
                        OR
                        (Typ = 'Monitor' AND Przekatna IS NOT NULL
                            AND Przekatna BETWEEN {Monitor.MinimalnaPrzekatna} AND {Monitor.MaksymalnaPrzekatna}
                            AND Procesor IS NULL AND RamGB IS NULL AND Rodzaj IS NULL)
                        OR
                        (Typ = 'Akcesorium' AND Rodzaj IS NOT NULL AND length(trim(Rodzaj)) > 0
                            AND Procesor IS NULL AND RamGB IS NULL AND Przekatna IS NULL)
                    )
                ) STRICT;

                CREATE TABLE IF NOT EXISTS Pracownicy (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    Imie TEXT NOT NULL CHECK (length(trim(Imie)) > 0),
                    Nazwisko TEXT NOT NULL CHECK (length(trim(Nazwisko)) > 0),
                    Dzial TEXT NOT NULL CHECK (length(trim(Dzial)) > 0)
                ) STRICT;

                CREATE TABLE IF NOT EXISTS Przydzialy (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    SprzetId INTEGER NOT NULL REFERENCES Sprzet(Id) ON DELETE RESTRICT,
                    PracownikId INTEGER NOT NULL REFERENCES Pracownicy(Id) ON DELETE RESTRICT,
                    DataPrzydzialu TEXT NOT NULL CHECK (
                        DataPrzydzialu GLOB '{WzorzecDaty}' AND DataPrzydzialu > '{MinimalnaData}'
                        AND strftime('%Y-%m-%dT%H:%M:%S', substr(DataPrzydzialu, 1, 19), '+0 seconds') IS substr(DataPrzydzialu, 1, 19)
                    ),
                    DataZwrotu TEXT CHECK (
                        DataZwrotu IS NULL OR (
                            DataZwrotu GLOB '{WzorzecDaty}' AND DataZwrotu >= DataPrzydzialu
                            AND strftime('%Y-%m-%dT%H:%M:%S', substr(DataZwrotu, 1, 19), '+0 seconds') IS substr(DataZwrotu, 1, 19)
                        )
                    )
                ) STRICT;

                CREATE TABLE IF NOT EXISTS ZgloszeniaSerwisowe (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    SprzetId INTEGER NOT NULL REFERENCES Sprzet(Id) ON DELETE RESTRICT,
                    Opis TEXT NOT NULL CHECK (length(trim(Opis)) > 0),
                    DataZgloszenia TEXT NOT NULL CHECK (
                        DataZgloszenia GLOB '{WzorzecDaty}' AND DataZgloszenia > '{MinimalnaData}'
                        AND strftime('%Y-%m-%dT%H:%M:%S', substr(DataZgloszenia, 1, 19), '+0 seconds') IS substr(DataZgloszenia, 1, 19)
                    ),
                    DataZakonczenia TEXT CHECK (
                        DataZakonczenia IS NULL OR (
                            DataZakonczenia GLOB '{WzorzecDaty}' AND DataZakonczenia >= DataZgloszenia
                            AND strftime('%Y-%m-%dT%H:%M:%S', substr(DataZakonczenia, 1, 19), '+0 seconds') IS substr(DataZakonczenia, 1, 19)
                        )
                    ),
                    Status INTEGER NOT NULL CHECK (Status IN (
                        {(int)StatusZgloszenia.Otwarte}, {(int)StatusZgloszenia.WTrakcie}, {(int)StatusZgloszenia.Zamkniete}
                    )),
                    CHECK ((Status = {(int)StatusZgloszenia.Zamkniete}) = (DataZakonczenia IS NOT NULL))
                ) STRICT;

                CREATE UNIQUE INDEX IF NOT EXISTS UX_Przydzialy_AktywnySprzet
                    ON Przydzialy (SprzetId) WHERE DataZwrotu IS NULL;

                CREATE UNIQUE INDEX IF NOT EXISTS UX_ZgloszeniaSerwisowe_NiezamknietySprzet
                    ON ZgloszeniaSerwisowe (SprzetId) WHERE Status <> {(int)StatusZgloszenia.Zamkniete};
                """;
            polecenie.ExecuteNonQuery();
            transakcja.Commit();
        }

        private static string PobierzDomyslnaSciezke()
        {
            var katalogDanych = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (string.IsNullOrEmpty(katalogDanych))
                throw new IOException("Nie znaleziono lokalnego folderu danych użytkownika.");

            return Path.Combine(katalogDanych, "ITAssetManager-University", "itassetmanager.db");
        }
    }
}
