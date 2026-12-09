using System.Globalization;
using ITAssetManager.Data;
using ITAssetManager.Models;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Repositories
{
    public class ZgloszenieRepository
    {
        private const int NaruszenieUnikalnosci = 2067;
        private const string ZapytanieOdczytu = """
            SELECT Id, SprzetId, Opis, DataZgloszenia, DataZakonczenia, Status FROM ZgloszeniaSerwisowe
            """;

        private readonly DatabaseManager baza;

        public ZgloszenieRepository(DatabaseManager baza)
        {
            this.baza = baza;
        }

        public int Utworz(int sprzetId, string opis, DateTime dataZgloszenia)
        {
            var zgloszenie = new ZgloszenieSerwisowe(sprzetId, opis, dataZgloszenia);
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction(deferred: false);
            using var sprawdz = polaczenie.CreateCommand();
            sprawdz.Transaction = transakcja;
            sprawdz.CommandText = "SELECT Status FROM Sprzet WHERE Id = $sprzetId;";
            sprawdz.Parameters.AddWithValue("$sprzetId", zgloszenie.SprzetId);

            if (sprawdz.ExecuteScalar() is not long status)
                throw new InvalidOperationException("Nie znaleziono sprzętu do zgłoszenia serwisowego.");

            if (status is not ((int)StatusSprzetu.Dostepny or (int)StatusSprzetu.Przydzielony))
                throw new InvalidOperationException("Sprzęt jest już w serwisie. Najpierw zamknij istniejące zgłoszenie.");

            using var zapisz = polaczenie.CreateCommand();
            zapisz.Transaction = transakcja;
            zapisz.CommandText = """
                INSERT INTO ZgloszeniaSerwisowe (SprzetId, Opis, DataZgloszenia, Status)
                VALUES ($sprzetId, $opis, $dataZgloszenia, $status)
                RETURNING Id;
                """;
            zapisz.Parameters.AddWithValue("$sprzetId", zgloszenie.SprzetId);
            zapisz.Parameters.AddWithValue("$opis", zgloszenie.Opis);
            zapisz.Parameters.AddWithValue("$dataZgloszenia",
                zgloszenie.DataZgloszenia.ToString(DatabaseManager.FormatDaty, CultureInfo.InvariantCulture));
            zapisz.Parameters.AddWithValue("$status", (int)zgloszenie.Status);

            int id;
            try
            {
                id = checked((int)(long)zapisz.ExecuteScalar()!);
            }
            catch (SqliteException blad) when (blad.SqliteExtendedErrorCode == NaruszenieUnikalnosci)
            {
                throw new InvalidOperationException("Sprzęt ma już niezakończone zgłoszenie serwisowe.", blad);
            }

            using var zmienStatus = polaczenie.CreateCommand();
            zmienStatus.Transaction = transakcja;
            zmienStatus.CommandText = "UPDATE Sprzet SET Status = $status WHERE Id = $sprzetId;";
            zmienStatus.Parameters.AddWithValue("$status", (int)StatusSprzetu.WSerwisie);
            zmienStatus.Parameters.AddWithValue("$sprzetId", zgloszenie.SprzetId);
            zmienStatus.ExecuteNonQuery();

            transakcja.Commit();
            return id;
        }

        public bool Rozpocznij(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction(deferred: false);
            var zgloszenie = PobierzPoId(polaczenie, id, transakcja);
            if (zgloszenie is null)
                return false;

            if (zgloszenie.Status != StatusZgloszenia.Otwarte)
                throw new InvalidOperationException("Prace serwisowe można rozpocząć tylko dla otwartego zgłoszenia.");

            using var zapisz = polaczenie.CreateCommand();
            zapisz.Transaction = transakcja;
            zapisz.CommandText = "UPDATE ZgloszeniaSerwisowe SET Status = $status WHERE Id = $id;";
            zapisz.Parameters.AddWithValue("$status", (int)StatusZgloszenia.WTrakcie);
            zapisz.Parameters.AddWithValue("$id", zgloszenie.Id);
            zapisz.ExecuteNonQuery();

            transakcja.Commit();
            return true;
        }

        public bool Zamknij(int id, DateTime dataZakonczenia)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction(deferred: false);
            var zgloszenie = PobierzPoId(polaczenie, id, transakcja);
            if (zgloszenie is null)
                return false;

            zgloszenie.Zamknij(dataZakonczenia);

            using var zapisz = polaczenie.CreateCommand();
            zapisz.Transaction = transakcja;
            zapisz.CommandText = """
                UPDATE ZgloszeniaSerwisowe SET Status = $status, DataZakonczenia = $dataZakonczenia
                WHERE Id = $id;
                """;
            zapisz.Parameters.AddWithValue("$status", (int)zgloszenie.Status);
            zapisz.Parameters.AddWithValue("$dataZakonczenia",
                dataZakonczenia.ToString(DatabaseManager.FormatDaty, CultureInfo.InvariantCulture));
            zapisz.Parameters.AddWithValue("$id", zgloszenie.Id);
            zapisz.ExecuteNonQuery();

            using var zmienStatus = polaczenie.CreateCommand();
            zmienStatus.Transaction = transakcja;
            zmienStatus.CommandText = """
                UPDATE Sprzet
                SET Status = CASE WHEN EXISTS (
                    SELECT 1 FROM Przydzialy WHERE SprzetId = $sprzetId AND DataZwrotu IS NULL
                ) THEN $przydzielony ELSE $dostepny END
                WHERE Id = $sprzetId;
                """;
            zmienStatus.Parameters.AddWithValue("$przydzielony", (int)StatusSprzetu.Przydzielony);
            zmienStatus.Parameters.AddWithValue("$dostepny", (int)StatusSprzetu.Dostepny);
            zmienStatus.Parameters.AddWithValue("$sprzetId", zgloszenie.SprzetId);
            zmienStatus.ExecuteNonQuery();

            transakcja.Commit();
            return true;
        }

        public ZgloszenieSerwisowe? PobierzPoId(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            return PobierzPoId(polaczenie, id);
        }

        public List<ZgloszenieSerwisowe> PobierzWszystkie()
        {
            return PobierzListe("");
        }

        public List<ZgloszenieSerwisowe> PobierzHistorieSprzetu(int sprzetId)
        {
            return PobierzListe("WHERE SprzetId = $sprzetId", sprzetId);
        }

        private List<ZgloszenieSerwisowe> PobierzListe(string warunek, int? sprzetId = null)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = $"{ZapytanieOdczytu}\n{warunek}\nORDER BY DataZgloszenia DESC, Id DESC;";
            if (sprzetId.HasValue)
                polecenie.Parameters.AddWithValue("$sprzetId", sprzetId.Value);

            using var czytnik = polecenie.ExecuteReader();
            var zgloszenia = new List<ZgloszenieSerwisowe>();
            while (czytnik.Read())
                zgloszenia.Add(OdczytajZgloszenie(czytnik));

            return zgloszenia;
        }

        private static ZgloszenieSerwisowe? PobierzPoId(SqliteConnection polaczenie, int id, SqliteTransaction? transakcja = null)
        {
            using var polecenie = polaczenie.CreateCommand();
            polecenie.Transaction = transakcja;
            polecenie.CommandText = ZapytanieOdczytu + "\nWHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);
            using var czytnik = polecenie.ExecuteReader();

            return czytnik.Read() ? OdczytajZgloszenie(czytnik) : null;
        }

        private static ZgloszenieSerwisowe OdczytajZgloszenie(SqliteDataReader czytnik)
        {
            var dataZgloszenia = DateTime.ParseExact(czytnik.GetString(3), DatabaseManager.FormatDaty, CultureInfo.InvariantCulture);
            DateTime? dataZakonczenia = czytnik.IsDBNull(4)
                ? null
                : DateTime.ParseExact(czytnik.GetString(4), DatabaseManager.FormatDaty, CultureInfo.InvariantCulture);

            return new ZgloszenieSerwisowe(czytnik.GetInt32(1), czytnik.GetString(2), dataZgloszenia,
                (StatusZgloszenia)czytnik.GetInt32(5), dataZakonczenia, czytnik.GetInt32(0));
        }
    }
}
