using ITAssetManager.Models;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Data
{
    public sealed class DatabaseManager
    {
        // Zapis od roku do ułamka sekundy pozwala porównywać daty w SQLite jako tekst.
        internal const string FormatDaty = "yyyy-MM-dd'T'HH:mm:ss.fffffff";
        private const string WzorzecDaty =
            "[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]T[0-2][0-9]:[0-5][0-9]:[0-5][0-9].[0-9][0-9][0-9][0-9][0-9][0-9][0-9]";
        private const string MinimalnaData = "0001-01-01T00:00:00.0000000";
        // Lista odpowiada znakom, które modele traktują jako białe w string.IsNullOrWhiteSpace.
        private const string BialeZnaki = "char(9,10,11,12,13,32,133,160,5760,8192,8193,8194,8195,8196,8197,8198,8199,8200,8201,8202,8232,8233,8239,8287,12288)";

        private readonly string sciezkaBazy;
        private readonly string ciagPolaczenia;

        internal string SciezkaBazy => sciezkaBazy;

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
                    Nazwa TEXT NOT NULL CHECK (length(trim(Nazwa, {BialeZnaki})) > 0),
                    NumerSeryjny TEXT NOT NULL UNIQUE CHECK (length(trim(NumerSeryjny, {BialeZnaki})) > 0),
                    Typ TEXT NOT NULL CHECK (Typ IN ('Laptop', 'Monitor', 'Akcesorium')),
                    Status INTEGER NOT NULL CHECK (Status IN (
                        {(int)StatusSprzetu.Dostepny}, {(int)StatusSprzetu.Przydzielony}, {(int)StatusSprzetu.WSerwisie}
                    )),
                    Procesor TEXT,
                    RamGB INTEGER,
                    Przekatna REAL,
                    Rodzaj TEXT,
                    CHECK (
                        (Typ = 'Laptop' AND Procesor IS NOT NULL AND length(trim(Procesor, {BialeZnaki})) > 0
                            AND RamGB IS NOT NULL AND RamGB BETWEEN 1 AND {int.MaxValue}
                            AND Przekatna IS NULL AND Rodzaj IS NULL)
                        OR
                        (Typ = 'Monitor' AND Przekatna IS NOT NULL AND Przekatna > 0 AND Przekatna <= {decimal.MaxValue}.0
                            AND Procesor IS NULL AND RamGB IS NULL AND Rodzaj IS NULL)
                        OR
                        (Typ = 'Akcesorium' AND Rodzaj IS NOT NULL AND length(trim(Rodzaj, {BialeZnaki})) > 0
                            AND Procesor IS NULL AND RamGB IS NULL AND Przekatna IS NULL)
                    )
                ) STRICT;

                CREATE TABLE IF NOT EXISTS Pracownicy (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    Imie TEXT NOT NULL CHECK (length(trim(Imie, {BialeZnaki})) > 0),
                    Nazwisko TEXT NOT NULL CHECK (length(trim(Nazwisko, {BialeZnaki})) > 0),
                    Dzial TEXT NOT NULL CHECK (length(trim(Dzial, {BialeZnaki})) > 0)
                ) STRICT;

                CREATE TABLE IF NOT EXISTS Przydzialy (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    SprzetId INTEGER NOT NULL REFERENCES Sprzet(Id) ON DELETE RESTRICT,
                    PracownikId INTEGER NOT NULL REFERENCES Pracownicy(Id) ON DELETE RESTRICT,
                    DataPrzydzialu TEXT NOT NULL CHECK (
                        DataPrzydzialu GLOB '{WzorzecDaty}' AND DataPrzydzialu > '{MinimalnaData}'
                        AND date(substr(DataPrzydzialu, 1, 10), '+0 days') IS substr(DataPrzydzialu, 1, 10)
                        AND substr(DataPrzydzialu, 12, 2) < '24'
                    ),
                    DataZwrotu TEXT CHECK (
                        DataZwrotu IS NULL OR (
                            DataZwrotu GLOB '{WzorzecDaty}' AND DataZwrotu >= DataPrzydzialu
                            AND date(substr(DataZwrotu, 1, 10), '+0 days') IS substr(DataZwrotu, 1, 10)
                            AND substr(DataZwrotu, 12, 2) < '24'
                        )
                    )
                ) STRICT;

                CREATE TABLE IF NOT EXISTS ZgloszeniaSerwisowe (
                    Id INTEGER PRIMARY KEY CHECK (Id BETWEEN 1 AND {int.MaxValue}),
                    SprzetId INTEGER NOT NULL REFERENCES Sprzet(Id) ON DELETE RESTRICT,
                    Opis TEXT NOT NULL CHECK (length(trim(Opis, {BialeZnaki})) > 0),
                    DataZgloszenia TEXT NOT NULL CHECK (
                        DataZgloszenia GLOB '{WzorzecDaty}' AND DataZgloszenia > '{MinimalnaData}'
                        AND date(substr(DataZgloszenia, 1, 10), '+0 days') IS substr(DataZgloszenia, 1, 10)
                        AND substr(DataZgloszenia, 12, 2) < '24'
                    ),
                    DataZakonczenia TEXT CHECK (
                        DataZakonczenia IS NULL OR (
                            DataZakonczenia GLOB '{WzorzecDaty}' AND DataZakonczenia >= DataZgloszenia
                            AND date(substr(DataZakonczenia, 1, 10), '+0 days') IS substr(DataZakonczenia, 1, 10)
                            AND substr(DataZakonczenia, 12, 2) < '24'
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

            return Path.Combine(katalogDanych, "ITAssetManager", "itassetmanager.db");
        }
    }
}
