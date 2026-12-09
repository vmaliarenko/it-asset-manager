using ITAssetManager.Data;
using ITAssetManager.Models;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Repositories
{
    public class PracownikRepository
    {
        private const int NaruszenieKluczaObcego = 787;
        private const int NaruszenieRegulyRestrict = 1811;
        private const string ZapytanieOdczytu = "SELECT Id, Imie, Nazwisko, Dzial FROM Pracownicy";

        private readonly DatabaseManager baza;

        public PracownikRepository(DatabaseManager baza)
        {
            this.baza = baza;
        }

        public int Dodaj(Pracownik pracownik)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = """
                INSERT INTO Pracownicy (Imie, Nazwisko, Dzial)
                VALUES ($imie, $nazwisko, $dzial)
                RETURNING Id;
                """;
            DodajParametryPracownika(polecenie, pracownik);

            return checked((int)(long)polecenie.ExecuteScalar()!);
        }

        public List<Pracownik> PobierzWszystkich()
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = ZapytanieOdczytu + " ORDER BY Id;";
            using var czytnik = polecenie.ExecuteReader();

            var pracownicy = new List<Pracownik>();
            while (czytnik.Read())
                pracownicy.Add(OdczytajPracownika(czytnik));

            return pracownicy;
        }

        public Pracownik? PobierzPoId(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = ZapytanieOdczytu + " WHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);
            using var czytnik = polecenie.ExecuteReader();

            return czytnik.Read() ? OdczytajPracownika(czytnik) : null;
        }

        public bool Aktualizuj(Pracownik pracownik)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = """
                UPDATE Pracownicy
                SET Imie = $imie, Nazwisko = $nazwisko, Dzial = $dzial
                WHERE Id = $id;
                """;
            DodajParametryPracownika(polecenie, pracownik);
            polecenie.Parameters.AddWithValue("$id", pracownik.Id);

            return polecenie.ExecuteNonQuery() > 0;
        }

        public bool Usun(int id)
        {
            using var polaczenie = baza.OtworzPolaczenie();
            using var polecenie = polaczenie.CreateCommand();
            polecenie.CommandText = "DELETE FROM Pracownicy WHERE Id = $id;";
            polecenie.Parameters.AddWithValue("$id", id);

            try
            {
                return polecenie.ExecuteNonQuery() > 0;
            }
            catch (SqliteException blad) when (
                blad.SqliteExtendedErrorCode is NaruszenieKluczaObcego or NaruszenieRegulyRestrict)
            {
                throw new InvalidOperationException("Nie można usunąć pracownika, ponieważ ma zapisane przydziały sprzętu.", blad);
            }
        }

        private static void DodajParametryPracownika(SqliteCommand polecenie, Pracownik pracownik)
        {
            polecenie.Parameters.AddWithValue("$imie", pracownik.Imie);
            polecenie.Parameters.AddWithValue("$nazwisko", pracownik.Nazwisko);
            polecenie.Parameters.AddWithValue("$dzial", pracownik.Dzial);
        }

        private static Pracownik OdczytajPracownika(SqliteDataReader czytnik)
        {
            return new Pracownik(czytnik.GetString(1), czytnik.GetString(2), czytnik.GetString(3), czytnik.GetInt32(0));
        }
    }
}
