using System.Globalization;
using ITAssetManager.Data;
using ITAssetManager.Models;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Repositories
{
    public class PrzydzialRepository
    {
        private const int NaruszenieUnikalnosci = 2067;
        private const string ZapytanieOdczytu = """
            SELECT Id, SprzetId, PracownikId, DataPrzydzialu, DataZwrotu FROM Przydzialy
            """;

        private readonly DatabaseManager baza;

        public PrzydzialRepository(DatabaseManager baza)
        {
            this.baza = baza;
        }

        public int Przydziel(int sprzetId, int pracownikId, DateTime dataPrzydzialu)
        {
            var przydzial = new Przydzial(sprzetId, pracownikId, dataPrzydzialu);
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction(deferred: false);
            using var sprawdz = polaczenie.CreateCommand();
            sprawdz.Transaction = transakcja;
            sprawdz.CommandText = "SELECT Status FROM Sprzet WHERE Id = $sprzetId;";
            sprawdz.Parameters.AddWithValue("$sprzetId", przydzial.SprzetId);

            if (sprawdz.ExecuteScalar() is not long status)
                throw new InvalidOperationException("Nie znaleziono sprzętu do przydzielenia.");

            if (status != (int)StatusSprzetu.Dostepny)
                throw new InvalidOperationException("Tylko dostępny sprzęt można przydzielić pracownikowi.");

            sprawdz.CommandText = "SELECT 1 FROM Pracownicy WHERE Id = $pracownikId;";
            sprawdz.Parameters.Clear();
            sprawdz.Parameters.AddWithValue("$pracownikId", przydzial.PracownikId);
            if (sprawdz.ExecuteScalar() is null)
                throw new InvalidOperationException("Nie znaleziono pracownika, któremu ma zostać przydzielony sprzęt.");

            using var zapisz = polaczenie.CreateCommand();
            zapisz.Transaction = transakcja;
            zapisz.CommandText = """
                INSERT INTO Przydzialy (SprzetId, PracownikId, DataPrzydzialu)
                VALUES ($sprzetId, $pracownikId, $dataPrzydzialu)
                RETURNING Id;
                """;
            zapisz.Parameters.AddWithValue("$sprzetId", przydzial.SprzetId);
            zapisz.Parameters.AddWithValue("$pracownikId", przydzial.PracownikId);
            zapisz.Parameters.AddWithValue("$dataPrzydzialu",
                przydzial.DataPrzydzialu.ToString(DatabaseManager.FormatDaty, CultureInfo.InvariantCulture));

            int id;
            try
            {
                id = checked((int)(long)zapisz.ExecuteScalar()!);
            }
            catch (SqliteException blad) when (blad.SqliteExtendedErrorCode == NaruszenieUnikalnosci)
            {
                throw new InvalidOperationException("Sprzęt ma już aktywny przydział.", blad);
            }

            using var zmienStatus = polaczenie.CreateCommand();
            zmienStatus.Transaction = transakcja;
            zmienStatus.CommandText = "UPDATE Sprzet SET Status = $status WHERE Id = $sprzetId;";
            zmienStatus.Parameters.AddWithValue("$status", (int)StatusSprzetu.Przydzielony);
            zmienStatus.Parameters.AddWithValue("$sprzetId", przydzial.SprzetId);
            zmienStatus.ExecuteNonQuery();

            transakcja.Commit();
            return id;
        }

        public bool ZarejestrujZwrot(int id, DateTime dataZwrotu)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var transakcja = polaczenie.BeginTransaction(deferred: false);
            var przydzial = PobierzPoId(polaczenie, id, transakcja);
            if (przydzial is null)
                return false;

            przydzial.ZarejestrujZwrot(dataZwrotu);

            using var zapisz = polaczenie.CreateCommand();
            zapisz.Transaction = transakcja;
            zapisz.CommandText = "UPDATE Przydzialy SET DataZwrotu = $dataZwrotu WHERE Id = $id;";
            zapisz.Parameters.AddWithValue("$dataZwrotu",
                dataZwrotu.ToString(DatabaseManager.FormatDaty, CultureInfo.InvariantCulture));
            zapisz.Parameters.AddWithValue("$id", przydzial.Id);
            zapisz.ExecuteNonQuery();

            using var zmienStatus = polaczenie.CreateCommand();
            zmienStatus.Transaction = transakcja;
            zmienStatus.CommandText = """
                UPDATE Sprzet SET Status = $dostepny
                WHERE Id = $sprzetId AND Status <> $wSerwisie;
                """;
            zmienStatus.Parameters.AddWithValue("$dostepny", (int)StatusSprzetu.Dostepny);
            zmienStatus.Parameters.AddWithValue("$wSerwisie", (int)StatusSprzetu.WSerwisie);
            zmienStatus.Parameters.AddWithValue("$sprzetId", przydzial.SprzetId);
            zmienStatus.ExecuteNonQuery();

            transakcja.Commit();
            return true;
        }

        public Przydzial? PobierzPoId(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            return PobierzPoId(polaczenie, id);
        }

        public List<Przydzial> PobierzWszystkie()
        {
            return PobierzListe("");
        }

        public List<Przydzial> PobierzAktywne()
        {
            return PobierzListe("WHERE DataZwrotu IS NULL");
        }

        public List<Przydzial> PobierzHistorieSprzetu(int sprzetId)
        {
            return PobierzListe("WHERE SprzetId = $sprzetId", sprzetId);
        }

        private List<Przydzial> PobierzListe(string warunek, int? sprzetId = null)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = $"{ZapytanieOdczytu}\n{warunek}\nORDER BY DataPrzydzialu DESC, Id DESC;";
            if (sprzetId.HasValue)
                polecenie.Parameters.AddWithValue("$sprzetId", sprzetId.Value);

            using var czytnik = polecenie.ExecuteReader();
            var przydzialy = new List<Przydzial>();
            while (czytnik.Read())
                przydzialy.Add(OdczytajPrzydzial(czytnik));

            return przydzialy;
        }

        private static Przydzial? PobierzPoId(SqliteConnection polaczenie, int id, SqliteTransaction? transakcja = null)
        {
            using var polecenie = polaczenie.CreateCommand();
            polecenie.Transaction = transakcja;
            polecenie.CommandText = ZapytanieOdczytu + "\nWHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);
            using var czytnik = polecenie.ExecuteReader();

            return czytnik.Read() ? OdczytajPrzydzial(czytnik) : null;
        }

        private static Przydzial OdczytajPrzydzial(SqliteDataReader czytnik)
        {
            var dataPrzydzialu = DateTime.ParseExact(czytnik.GetString(3), DatabaseManager.FormatDaty, CultureInfo.InvariantCulture);
            DateTime? dataZwrotu = czytnik.IsDBNull(4)
                ? null
                : DateTime.ParseExact(czytnik.GetString(4), DatabaseManager.FormatDaty, CultureInfo.InvariantCulture);

            return new Przydzial(czytnik.GetInt32(1), czytnik.GetInt32(2), dataPrzydzialu, dataZwrotu, czytnik.GetInt32(0));
        }
    }
}
