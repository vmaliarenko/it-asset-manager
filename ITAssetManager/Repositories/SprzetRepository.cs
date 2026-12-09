using ITAssetManager.Data;
using ITAssetManager.Models;
using Microsoft.Data.Sqlite;
using Monitor = ITAssetManager.Models.Monitor;

namespace ITAssetManager.Repositories
{
    public class SprzetRepository
    {
        private const int NaruszenieUnikalnosci = 2067;
        private const int NaruszenieKluczaObcego = 787;
        private const int NaruszenieRegulyRestrict = 1811;
        private const string ZapytanieOdczytu = """
            SELECT Id, Nazwa, NumerSeryjny, Typ, Status, Procesor, RamGB, Przekatna, Rodzaj
            FROM Sprzet
            """;

        private readonly DatabaseManager baza;

        public SprzetRepository(DatabaseManager baza)
        {
            this.baza = baza;
        }

        public int Dodaj(Sprzet sprzet)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = """
                INSERT INTO Sprzet (Nazwa, NumerSeryjny, Typ, Status, Procesor, RamGB, Przekatna, Rodzaj)
                VALUES ($nazwa, $numerSeryjny, $typ, $status, $procesor, $ramGB, $przekatna, $rodzaj)
                RETURNING Id;
                """;
            DodajParametrySprzetu(polecenie, sprzet);
            polecenie.Parameters.AddWithValue("$status", (int)StatusSprzetu.Dostepny);

            try
            {
                return checked((int)(long)polecenie.ExecuteScalar()!);
            }
            catch (SqliteException blad) when (blad.SqliteExtendedErrorCode == NaruszenieUnikalnosci)
            {
                throw new InvalidOperationException("Sprzęt o tym numerze seryjnym już istnieje.", blad);
            }
        }

        public List<Sprzet> PobierzWszystkie()
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = ZapytanieOdczytu + "\nORDER BY Id;";
            using var czytnik = polecenie.ExecuteReader();

            var sprzety = new List<Sprzet>();
            while (czytnik.Read())
                sprzety.Add(OdczytajSprzet(czytnik));

            return sprzety;
        }

        public Sprzet? PobierzPoId(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = ZapytanieOdczytu + "\nWHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);
            using var czytnik = polecenie.ExecuteReader();

            return czytnik.Read() ? OdczytajSprzet(czytnik) : null;
        }

        public bool Aktualizuj(Sprzet sprzet)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.Transaction = transakcja;
            polecenie.CommandText = """
                UPDATE Sprzet
                SET Nazwa = $nazwa, NumerSeryjny = $numerSeryjny, Procesor = $procesor,
                    RamGB = $ramGB, Przekatna = $przekatna, Rodzaj = $rodzaj
                WHERE Id = $id AND Typ = $typ;
                """;
            DodajParametrySprzetu(polecenie, sprzet);
            polecenie.Parameters.AddWithValue("$id", sprzet.Id);

            try
            {
                bool zaktualizowano = polecenie.ExecuteNonQuery() > 0;
                if (!zaktualizowano)
                {
                    // Ta sama transakcja pozwala odróżnić brak rekordu od próby zmiany typu.
                    polecenie.CommandText = "SELECT Typ FROM Sprzet WHERE Id = $id;";
                    polecenie.Parameters.Clear();
                    polecenie.Parameters.AddWithValue("$id", sprzet.Id);
                    if (polecenie.ExecuteScalar() is not null)
                        throw new InvalidOperationException("Nie można zmienić typu istniejącego sprzętu.");
                }

                transakcja.Commit();
                return zaktualizowano;
            }
            catch (SqliteException blad) when (blad.SqliteExtendedErrorCode == NaruszenieUnikalnosci)
            {
                throw new InvalidOperationException("Sprzęt o tym numerze seryjnym już istnieje.", blad);
            }
        }

        public bool Usun(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = "DELETE FROM Sprzet WHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);

            try
            {
                return polecenie.ExecuteNonQuery() > 0;
            }
            catch (SqliteException blad) when (
                blad.SqliteExtendedErrorCode is NaruszenieKluczaObcego or NaruszenieRegulyRestrict)
            {
                throw new InvalidOperationException("Nie można usunąć sprzętu, ponieważ ma zapisane przydziały lub zgłoszenia serwisowe.", blad);
            }
        }

        private static void DodajParametrySprzetu(SqliteCommand polecenie, Sprzet sprzet)
        {
            string typ = sprzet switch
            {
                Laptop => nameof(Laptop),
                Monitor => nameof(Monitor),
                Akcesorium => nameof(Akcesorium),
                _ => throw new ArgumentException("Nieobsługiwany typ sprzętu.", nameof(sprzet))
            };

            polecenie.Parameters.AddWithValue("$typ", typ);
            polecenie.Parameters.AddWithValue("$nazwa", sprzet.Nazwa);
            polecenie.Parameters.AddWithValue("$numerSeryjny", sprzet.NumerSeryjny);
            polecenie.Parameters.AddWithValue("$procesor", (object?)(sprzet as Laptop)?.Procesor ?? DBNull.Value);
            polecenie.Parameters.AddWithValue("$ramGB", (object?)(sprzet as Laptop)?.RamGB ?? DBNull.Value);
            polecenie.Parameters.AddWithValue("$przekatna", (object?)(sprzet as Monitor)?.Przekatna ?? DBNull.Value);
            polecenie.Parameters.AddWithValue("$rodzaj", (object?)(sprzet as Akcesorium)?.Rodzaj ?? DBNull.Value);
        }

        private static Sprzet OdczytajSprzet(SqliteDataReader czytnik)
        {
            int id = czytnik.GetInt32(0);
            string nazwa = czytnik.GetString(1);
            string numerSeryjny = czytnik.GetString(2);
            string typ = czytnik.GetString(3);
            var status = (StatusSprzetu)czytnik.GetInt32(4);

            // Schemat wymaga wartości w polach wybranego typu. Pozostałe pola zawierają NULL.
            return typ switch
            {
                nameof(Laptop) => new Laptop(nazwa, numerSeryjny, czytnik.GetString(5), czytnik.GetInt32(6), status, id),
                nameof(Monitor) => new Monitor(nazwa, numerSeryjny, OdczytajPrzekatna(czytnik, 7), status, id),
                nameof(Akcesorium) => new Akcesorium(nazwa, numerSeryjny, czytnik.GetString(8), status, id),
                _ => throw new InvalidDataException($"Nieznany typ sprzętu w bazie danych: {typ}.")
            };
        }

        private static decimal OdczytajPrzekatna(SqliteDataReader czytnik, int kolumna)
        {
            double przekatna = czytnik.GetDouble(kolumna);
            // SQLite REAL zaokrągla decimal.MaxValue do wartości double tuż powyżej jego zakresu.
            return przekatna == (double)decimal.MaxValue ? decimal.MaxValue : (decimal)przekatna;
        }
    }
}
