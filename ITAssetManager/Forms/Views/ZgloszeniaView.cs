using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms.Views
{
    public partial class ZgloszeniaView : UserControl
    {
        private static readonly CultureInfo KulturaPolska = CultureInfo.GetCultureInfo("pl-PL");

        private readonly ZgloszenieRepository? repozytorium;
        private readonly SprzetRepository? repozytoriumSprzetu;
        private List<WierszZgloszenia> zgloszenia = [];
        private bool odczytNieudany;

        public ZgloszeniaView()
        {
            InitializeComponent();
            statusFiltr.Items.Add("Wszystkie");
            foreach (var status in Enum.GetValues<StatusZgloszenia>())
                statusFiltr.Items.Add(NazwaStatusu(status));

            statusFiltr.SelectedIndex = 0;
        }

        internal ZgloszeniaView(ZgloszenieRepository repozytorium, SprzetRepository repozytoriumSprzetu) : this()
        {
            this.repozytorium = repozytorium;
            this.repozytoriumSprzetu = repozytoriumSprzetu;
            szukajPole.TextChanged += (_, _) => WyswietlListe(WybranyWiersz()?.Zgloszenie.Id);
            statusFiltr.SelectedIndexChanged += (_, _) => WyswietlListe(WybranyWiersz()?.Zgloszenie.Id);
            tabela.SelectionChanged += (_, _) => UstawDostepnoscPrzyciskow();
            dodajPrzycisk.Click += (_, _) => OtworzDialog();
            rozpocznijPrzycisk.Click += (_, _) =>
            {
                if (WybranyWiersz() is { Zgloszenie.Status: StatusZgloszenia.Otwarte } wiersz)
                    ZmienStatus(wiersz.Zgloszenie.Id, zamknij: false);
            };
            zamknijPrzycisk.Click += (_, _) => PotwierdzZamkniecie();
        }

        internal void Odswiez()
        {
            OdswiezListe(WybranyWiersz()?.Zgloszenie.Id);
        }

        private void OdswiezListe(int? zaznaczoneId)
        {
            if (repozytorium is null || repozytoriumSprzetu is null)
                return;

            PokazBlad("");
            try
            {
                var zapisy = repozytorium.PobierzWszystkie();
                var sprzety = repozytoriumSprzetu.PobierzWszystkie().ToDictionary(sprzet => sprzet.Id);
                zgloszenia = zapisy.Select(zgloszenie =>
                {
                    var sprzet = sprzety.GetValueOrDefault(zgloszenie.SprzetId);
                    return new WierszZgloszenia(zgloszenie, sprzet?.Nazwa ?? "Nieznany sprzęt", sprzet?.NumerSeryjny ?? "—");
                }).ToList();
                odczytNieudany = false;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                zgloszenia = [];
                odczytNieudany = true;
                PokazBlad("Nie udało się odczytać listy zgłoszeń. Otwórz ponownie sekcję, aby spróbować jeszcze raz.");
            }

            WyswietlListe(zaznaczoneId);
        }

        private void WyswietlListe(int? zaznaczoneId)
        {
            string fraza = szukajPole.Text.Trim();
            tabela.Rows.Clear();
            DataGridViewRow? wierszDoZaznaczenia = null;

            foreach (var zapis in zgloszenia)
            {
                var zgloszenie = zapis.Zgloszenie;
                string status = NazwaStatusu(zgloszenie.Status);
                if (statusFiltr.SelectedIndex > 0 && status != statusFiltr.Text)
                    continue;

                if (fraza.Length > 0 &&
                    KulturaPolska.CompareInfo.IndexOf(zapis.Sprzet, fraza, CompareOptions.IgnoreCase) < 0 &&
                    KulturaPolska.CompareInfo.IndexOf(zgloszenie.Opis, fraza, CompareOptions.IgnoreCase) < 0 &&
                    !zapis.NumerSeryjny.Contains(fraza, StringComparison.OrdinalIgnoreCase))
                    continue;

                int indeks = tabela.Rows.Add(zgloszenie.Id, zapis.Sprzet, zapis.NumerSeryjny, zgloszenie.Opis,
                    zgloszenie.DataZgloszenia.ToString("dd.MM.yyyy HH:mm", KulturaPolska),
                    zgloszenie.DataZakonczenia?.ToString("dd.MM.yyyy HH:mm", KulturaPolska) ?? "—", status);
                var wiersz = tabela.Rows[indeks];
                wiersz.Tag = zapis;
                wiersz.Cells[kolumnaSprzet.Index].ToolTipText = zapis.Sprzet;
                wiersz.Cells[kolumnaNumer.Index].ToolTipText = zapis.NumerSeryjny;
                wiersz.Cells[kolumnaOpis.Index].ToolTipText = zgloszenie.Opis;
                if (zgloszenie.Id == zaznaczoneId)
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
                licznik.Text += zgloszenia.Count == 0
                    ? "  ·  Brak zgłoszeń serwisowych."
                    : "  ·  Żadne zgłoszenie nie pasuje do filtrów.";
            }

            UstawDostepnoscPrzyciskow();
        }

        private WierszZgloszenia? WybranyWiersz()
        {
            return tabela.SelectedRows.Count == 1 ? tabela.SelectedRows[0].Tag as WierszZgloszenia : null;
        }

        private void UstawDostepnoscPrzyciskow()
        {
            var status = WybranyWiersz()?.Zgloszenie.Status;
            rozpocznijPrzycisk.Enabled = status == StatusZgloszenia.Otwarte;
            zamknijPrzycisk.Enabled = status is StatusZgloszenia.Otwarte or StatusZgloszenia.WTrakcie;
        }

        private void OtworzDialog()
        {
            if (repozytorium is null || repozytoriumSprzetu is null)
                return;

            PokazBlad("");
            try
            {
                using var dialog = new ZgloszenieDialog(repozytorium, repozytoriumSprzetu.PobierzWszystkie());
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    OdswiezListe(dialog.ZapisaneId);
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                PokazBlad("Nie udało się wczytać sprzętu do zgłoszenia. Spróbuj ponownie.");
            }
        }

        private void PotwierdzZamkniecie()
        {
            if (WybranyWiersz() is not { Zgloszenie.Status: StatusZgloszenia.Otwarte or StatusZgloszenia.WTrakcie } zapis)
                return;

            var wynik = MessageBox.Show(this,
                $"Czy zamknąć zgłoszenie nr {zapis.Zgloszenie.Id} dla sprzętu „{zapis.Sprzet}” (nr seryjny {zapis.NumerSeryjny})?",
                "Potwierdzenie zamknięcia zgłoszenia", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (wynik == DialogResult.Yes)
                ZmienStatus(zapis.Zgloszenie.Id, zamknij: true);
        }

        private void ZmienStatus(int id, bool zamknij)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                bool zapisano = zamknij ? repozytorium.Zamknij(id, DateTime.Now) : repozytorium.Rozpocznij(id);
                OdswiezListe(id);
                if (!zapisano && !odczytNieudany)
                    PokazBlad("Tego zgłoszenia nie ma już w ewidencji.");
            }
            catch (InvalidOperationException blad)
            {
                OdswiezListe(id);
                if (!odczytNieudany)
                    PokazBlad(blad.Message);
            }
            catch (ArgumentOutOfRangeException)
            {
                PokazBlad("Data zakończenia nie może być wcześniejsza niż data zgłoszenia. Sprawdź datę i godzinę systemową.");
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                PokazBlad(zamknij ? "Nie udało się zamknąć zgłoszenia. Spróbuj ponownie."
                    : "Nie udało się rozpocząć naprawy. Spróbuj ponownie.");
            }
        }

        private void PokazBlad(string komunikat)
        {
            bladListy.Text = komunikat;
            bladListy.Visible = komunikat.Length > 0;
        }

        private static string NazwaStatusu(StatusZgloszenia status)
        {
            return status switch
            {
                StatusZgloszenia.Otwarte => "Otwarte",
                StatusZgloszenia.WTrakcie => "W trakcie",
                StatusZgloszenia.Zamkniete => "Zamknięte",
                _ => "Nieznany"
            };
        }

        private sealed record WierszZgloszenia(ZgloszenieSerwisowe Zgloszenie, string Sprzet, string NumerSeryjny);
    }
}
