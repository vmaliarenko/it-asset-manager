using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;
using Monitor = ITAssetManager.Models.Monitor;

namespace ITAssetManager.Forms.Views
{
    public partial class SprzetView : UserControl
    {
        private readonly SprzetRepository? repozytorium;
        private List<Sprzet> sprzety = [];
        private bool odczytNieudany;

        public SprzetView()
        {
            InitializeComponent();
            typFiltr.Items.AddRange(["Wszystkie typy", nameof(Laptop), nameof(Monitor), nameof(Akcesorium)]);
            statusFiltr.Items.Add("Wszystkie statusy");
            foreach (var status in Enum.GetValues<StatusSprzetu>())
                statusFiltr.Items.Add(NazwaStatusu(status));

            typFiltr.SelectedIndex = 0;
            statusFiltr.SelectedIndex = 0;
        }

        internal SprzetView(SprzetRepository repozytorium) : this()
        {
            this.repozytorium = repozytorium;
            szukajPole.TextChanged += (_, _) => WyswietlListe(WybranySprzet()?.Id);
            typFiltr.SelectedIndexChanged += (_, _) => WyswietlListe(WybranySprzet()?.Id);
            statusFiltr.SelectedIndexChanged += (_, _) => WyswietlListe(WybranySprzet()?.Id);
            tabela.SelectionChanged += (_, _) => UstawDostepnoscPrzyciskow();
            dodajPrzycisk.Click += (_, _) => OtworzDialog();
            edytujPrzycisk.Click += (_, _) =>
            {
                if (WybranySprzet() is Sprzet sprzet)
                    OtworzDialog(sprzet);
            };
            usunPrzycisk.Click += (_, _) => PotwierdzUsuniecie();
        }

        internal void Odswiez()
        {
            OdswiezListe(WybranySprzet()?.Id);
        }

        private void OdswiezListe(int? zaznaczoneId)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                sprzety = repozytorium.PobierzWszystkie();
                odczytNieudany = false;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                sprzety = [];
                odczytNieudany = true;
                PokazBlad("Nie udało się odczytać listy sprzętu. Otwórz ponownie sekcję, aby spróbować jeszcze raz.");
            }

            WyswietlListe(zaznaczoneId);
        }

        private void WyswietlListe(int? zaznaczoneId)
        {
            string szukanaFraza = szukajPole.Text.Trim();
            var porownanie = CultureInfo.CurrentCulture.CompareInfo;
            tabela.Rows.Clear();
            DataGridViewRow? wierszDoZaznaczenia = null;

            foreach (var sprzet in sprzety)
            {
                string typ = sprzet.GetType().Name;
                string status = NazwaStatusu(sprzet.Status);
                if (typFiltr.SelectedIndex > 0 && typ != typFiltr.Text ||
                    statusFiltr.SelectedIndex > 0 && status != statusFiltr.Text)
                    continue;

                if (szukanaFraza.Length > 0 &&
                    porownanie.IndexOf(sprzet.Nazwa, szukanaFraza, CompareOptions.IgnoreCase) < 0 &&
                    !sprzet.NumerSeryjny.Contains(szukanaFraza, StringComparison.OrdinalIgnoreCase))
                    continue;

                string opis = sprzet.PobierzOpis();
                int indeks = tabela.Rows.Add(sprzet.Id, sprzet.Nazwa, typ, sprzet.NumerSeryjny, opis, status);
                var wiersz = tabela.Rows[indeks];
                wiersz.Cells[kolumnaNazwa.Index].ToolTipText = sprzet.Nazwa;
                wiersz.Cells[kolumnaOpis.Index].ToolTipText = opis;
                wiersz.Tag = sprzet;
                if (sprzet.Id == zaznaczoneId)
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
                licznik.Text += sprzety.Count == 0
                    ? "  ·  Brak sprzętu w ewidencji."
                    : "  ·  Żaden sprzęt nie pasuje do filtrów.";
            }

            UstawDostepnoscPrzyciskow();
        }

        private Sprzet? WybranySprzet()
        {
            return tabela.SelectedRows.Count == 1 ? tabela.SelectedRows[0].Tag as Sprzet : null;
        }

        private void UstawDostepnoscPrzyciskow()
        {
            bool maZaznaczenie = WybranySprzet() is not null;
            edytujPrzycisk.Enabled = maZaznaczenie;
            usunPrzycisk.Enabled = maZaznaczenie;
        }

        private void OtworzDialog(Sprzet? sprzet = null)
        {
            if (repozytorium is null)
                return;

            using var dialog = new SprzetDialog(repozytorium, sprzet);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                OdswiezListe(dialog.ZapisaneId);
        }

        private void PotwierdzUsuniecie()
        {
            if (WybranySprzet() is not Sprzet sprzet)
                return;

            var wynik = MessageBox.Show(this, $"Czy usunąć sprzęt „{sprzet.Nazwa}” (nr seryjny {sprzet.NumerSeryjny})?",
                "Usuwanie sprzętu", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (wynik == DialogResult.Yes)
                UsunSprzet(sprzet.Id);
        }

        private void UsunSprzet(int id)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                bool usunieto = repozytorium.Usun(id);
                OdswiezListe(null);
                if (!usunieto && !odczytNieudany)
                    PokazBlad("Tego sprzętu nie ma już w ewidencji.");
            }
            catch (InvalidOperationException blad) when (blad.InnerException is SqliteException)
            {
                PokazBlad(blad.Message);
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException)
            {
                PokazBlad("Nie udało się usunąć sprzętu. Spróbuj ponownie.");
            }
        }

        private void PokazBlad(string komunikat)
        {
            bladListy.Text = komunikat;
            bladListy.Visible = komunikat.Length > 0;
        }

        private static string NazwaStatusu(StatusSprzetu status)
        {
            return status switch
            {
                StatusSprzetu.Dostepny => "Dostępny",
                StatusSprzetu.Przydzielony => "Przydzielony",
                StatusSprzetu.WSerwisie => "W serwisie",
                _ => "Nieznany"
            };
        }
    }
}
