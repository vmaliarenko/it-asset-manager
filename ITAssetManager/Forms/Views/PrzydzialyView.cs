using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms.Views
{
    public partial class PrzydzialyView : UserControl
    {
        private static readonly CultureInfo KulturaPolska = CultureInfo.GetCultureInfo("pl-PL");

        private readonly PrzydzialRepository? repozytorium;
        private readonly SprzetRepository? repozytoriumSprzetu;
        private readonly PracownikRepository? repozytoriumPracownikow;
        private List<WierszPrzydzialu> przydzialy = [];
        private bool odczytNieudany;

        public PrzydzialyView()
        {
            InitializeComponent();
            statusFiltr.Items.AddRange(["Wszystkie", "Aktywne", "Zwrócone"]);
            statusFiltr.SelectedIndex = 0;
        }

        internal PrzydzialyView(PrzydzialRepository repozytorium, SprzetRepository repozytoriumSprzetu,
            PracownikRepository repozytoriumPracownikow) : this()
        {
            this.repozytorium = repozytorium;
            this.repozytoriumSprzetu = repozytoriumSprzetu;
            this.repozytoriumPracownikow = repozytoriumPracownikow;
            szukajPole.TextChanged += (_, _) => WyswietlListe(WybranyWiersz()?.Przydzial.Id);
            statusFiltr.SelectedIndexChanged += (_, _) => WyswietlListe(WybranyWiersz()?.Przydzial.Id);
            tabela.SelectionChanged += (_, _) => UstawDostepnoscZwrotu();
            dodajPrzycisk.Click += (_, _) => OtworzDialog();
            zwrotPrzycisk.Click += (_, _) => PotwierdzZwrot();
        }

        internal void Odswiez()
        {
            OdswiezListe(WybranyWiersz()?.Przydzial.Id);
        }

        private void OdswiezListe(int? zaznaczoneId)
        {
            if (repozytorium is null || repozytoriumSprzetu is null || repozytoriumPracownikow is null)
                return;

            PokazBlad("");
            try
            {
                var zapisy = repozytorium.PobierzWszystkie();
                var sprzety = repozytoriumSprzetu.PobierzWszystkie().ToDictionary(sprzet => sprzet.Id);
                var pracownicy = repozytoriumPracownikow.PobierzWszystkich().ToDictionary(pracownik => pracownik.Id);
                przydzialy = zapisy.Select(przydzial =>
                {
                    var sprzet = sprzety.GetValueOrDefault(przydzial.SprzetId);
                    var pracownik = pracownicy.GetValueOrDefault(przydzial.PracownikId);
                    string nazwaPracownika = pracownik is null ? "Nieznany pracownik" : $"{pracownik.Imie} {pracownik.Nazwisko}";
                    return new WierszPrzydzialu(przydzial, sprzet?.Nazwa ?? "Nieznany sprzęt",
                        sprzet?.NumerSeryjny ?? "—", $"#{przydzial.PracownikId} · {nazwaPracownika}");
                }).ToList();
                odczytNieudany = false;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                przydzialy = [];
                odczytNieudany = true;
                PokazBlad("Nie udało się odczytać listy przydziałów. Otwórz ponownie sekcję, aby spróbować jeszcze raz.");
            }

            WyswietlListe(zaznaczoneId);
        }

        private void WyswietlListe(int? zaznaczoneId)
        {
            string fraza = szukajPole.Text.Trim();
            tabela.Rows.Clear();
            DataGridViewRow? wierszDoZaznaczenia = null;

            foreach (var zapis in przydzialy)
            {
                var przydzial = zapis.Przydzial;
                bool zwrocony = przydzial.DataZwrotu.HasValue;
                if (statusFiltr.SelectedIndex == 1 && zwrocony || statusFiltr.SelectedIndex == 2 && !zwrocony)
                    continue;

                if (fraza.Length > 0 &&
                    KulturaPolska.CompareInfo.IndexOf(zapis.Sprzet, fraza, CompareOptions.IgnoreCase) < 0 &&
                    KulturaPolska.CompareInfo.IndexOf(zapis.Pracownik, fraza, CompareOptions.IgnoreCase) < 0 &&
                    !zapis.NumerSeryjny.Contains(fraza, StringComparison.OrdinalIgnoreCase))
                    continue;

                int indeks = tabela.Rows.Add(przydzial.Id, zapis.Sprzet, zapis.NumerSeryjny, zapis.Pracownik,
                    przydzial.DataPrzydzialu.ToString("dd.MM.yyyy HH:mm", KulturaPolska),
                    przydzial.DataZwrotu?.ToString("dd.MM.yyyy HH:mm", KulturaPolska) ?? "—",
                    zwrocony ? "Zwrócony" : "Aktywny");
                var wiersz = tabela.Rows[indeks];
                wiersz.Tag = zapis;
                wiersz.Cells[kolumnaSprzet.Index].ToolTipText = zapis.Sprzet;
                wiersz.Cells[kolumnaNumer.Index].ToolTipText = zapis.NumerSeryjny;
                wiersz.Cells[kolumnaPracownik.Index].ToolTipText = zapis.Pracownik;
                if (przydzial.Id == zaznaczoneId)
                    wierszDoZaznaczenia = wiersz;
            }

            tabela.CurrentCell = wierszDoZaznaczenia?.Cells[0];
            tabela.ClearSelection();
            if (wierszDoZaznaczenia is not null)
                wierszDoZaznaczenia.Selected = true;

            int liczba = tabela.Rows.Count;
            licznik.Text = $"Wyświetlono: {liczba}";
            if (liczba == 0 && !odczytNieudany)
            {
                licznik.Text += przydzialy.Count == 0
                    ? "  ·  Brak przydziałów w ewidencji."
                    : "  ·  Żaden przydział nie pasuje do filtrów.";
            }

            UstawDostepnoscZwrotu();
        }

        private WierszPrzydzialu? WybranyWiersz()
        {
            return tabela.SelectedRows.Count == 1 ? tabela.SelectedRows[0].Tag as WierszPrzydzialu : null;
        }

        private void UstawDostepnoscZwrotu()
        {
            zwrotPrzycisk.Enabled = WybranyWiersz()?.Przydzial is { DataZwrotu: null };
        }

        private void OtworzDialog()
        {
            if (repozytorium is null || repozytoriumSprzetu is null || repozytoriumPracownikow is null)
                return;

            PokazBlad("");
            try
            {
                using var dialog = new PrzydzialDialog(repozytorium, repozytoriumSprzetu.PobierzWszystkie(),
                    repozytoriumPracownikow.PobierzWszystkich());
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    OdswiezListe(dialog.ZapisaneId);
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                PokazBlad("Nie udało się wczytać sprzętu lub pracowników do przydziału. Spróbuj ponownie.");
            }
        }

        private void PotwierdzZwrot()
        {
            if (WybranyWiersz() is not { Przydzial.DataZwrotu: null } zapis)
                return;

            var wynik = MessageBox.Show(this,
                $"Czy zarejestrować zwrot sprzętu „{zapis.Sprzet}” (nr seryjny {zapis.NumerSeryjny}) od pracownika: {zapis.Pracownik}?",
                "Potwierdzenie zwrotu", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (wynik == DialogResult.Yes)
                ZarejestrujZwrot(zapis.Przydzial.Id);
        }

        private void ZarejestrujZwrot(int id)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                bool zapisano = repozytorium.ZarejestrujZwrot(id, DateTime.Now);
                OdswiezListe(id);
                if (!zapisano && !odczytNieudany)
                    PokazBlad("Tego przydziału nie ma już w ewidencji.");
            }
            catch (InvalidOperationException blad)
            {
                OdswiezListe(id);
                if (!odczytNieudany)
                    PokazBlad(blad.Message);
            }
            catch (ArgumentOutOfRangeException)
            {
                PokazBlad("Data zwrotu nie może być wcześniejsza niż data przydziału. Sprawdź datę i godzinę systemową.");
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                PokazBlad("Nie udało się zarejestrować zwrotu. Spróbuj ponownie.");
            }
        }

        private void PokazBlad(string komunikat)
        {
            bladListy.Text = komunikat;
            bladListy.Visible = komunikat.Length > 0;
        }

        private sealed record WierszPrzydzialu(Przydzial Przydzial, string Sprzet, string NumerSeryjny, string Pracownik);
    }
}
