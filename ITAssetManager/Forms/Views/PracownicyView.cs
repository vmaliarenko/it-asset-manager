using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms.Views
{
    public partial class PracownicyView : UserControl
    {
        private readonly PracownikRepository? repozytorium;
        private List<Pracownik> pracownicy = [];
        private bool odczytNieudany;

        public PracownicyView()
        {
            InitializeComponent();
            dzialFiltr.Items.Add("Wszystkie działy");
            dzialFiltr.SelectedIndex = 0;
        }

        internal PracownicyView(PracownikRepository repozytorium) : this()
        {
            this.repozytorium = repozytorium;
            szukajPole.TextChanged += FiltrZmieniony;
            dzialFiltr.SelectedIndexChanged += FiltrZmieniony;
            tabela.SelectionChanged += (_, _) => UstawDostepnoscPrzyciskow();
            dodajPrzycisk.Click += (_, _) => OtworzDialog();
            edytujPrzycisk.Click += (_, _) =>
            {
                if (WybranyPracownik() is Pracownik pracownik)
                    OtworzDialog(pracownik);
            };
            usunPrzycisk.Click += (_, _) => PotwierdzUsuniecie();
        }

        internal void Odswiez()
        {
            OdswiezListe(WybranyPracownik()?.Id);
        }

        private void OdswiezListe(int? zaznaczoneId)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                pracownicy = repozytorium.PobierzWszystkich();
                OdswiezDzialy();
                odczytNieudany = false;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                pracownicy = [];
                odczytNieudany = true;
                PokazBlad("Nie udało się odczytać listy pracowników. Otwórz ponownie sekcję, aby spróbować jeszcze raz.");
            }

            WyswietlListe(zaznaczoneId);
        }

        private void OdswiezDzialy()
        {
            string? wybranyDzial = WybranyDzial();
            var porownanie = StringComparer.CurrentCultureIgnoreCase;
            var dzialy = pracownicy.Select(pracownik => pracownik.Dzial)
                .Distinct(porownanie)
                .OrderBy(dzial => dzial, porownanie)
                .ToArray();

            dzialFiltr.SelectedIndexChanged -= FiltrZmieniony;
            dzialFiltr.BeginUpdate();
            try
            {
                dzialFiltr.Items.Clear();
                dzialFiltr.Items.Add("Wszystkie działy");
                dzialFiltr.Items.AddRange(dzialy);
                int indeksDzialu = Array.FindIndex(dzialy, dzial => porownanie.Equals(dzial, wybranyDzial));
                dzialFiltr.SelectedIndex = indeksDzialu + 1;
            }
            finally
            {
                dzialFiltr.EndUpdate();
                dzialFiltr.SelectedIndexChanged += FiltrZmieniony;
            }
        }

        private void FiltrZmieniony(object? nadawca, EventArgs argumenty)
        {
            WyswietlListe(WybranyPracownik()?.Id);
        }

        private string? WybranyDzial()
        {
            return dzialFiltr.SelectedIndex > 0 ? dzialFiltr.SelectedItem as string : null;
        }

        private void WyswietlListe(int? zaznaczoneId)
        {
            string fraza = szukajPole.Text.Trim();
            string? dzial = WybranyDzial();
            var porownanie = CultureInfo.CurrentCulture.CompareInfo;
            tabela.Rows.Clear();
            DataGridViewRow? wierszDoZaznaczenia = null;

            foreach (var pracownik in pracownicy)
            {
                if (dzial is not null && !string.Equals(dzial, pracownik.Dzial, StringComparison.CurrentCultureIgnoreCase))
                    continue;

                if (fraza.Length > 0 &&
                    porownanie.IndexOf(pracownik.Imie, fraza, CompareOptions.IgnoreCase) < 0 &&
                    porownanie.IndexOf(pracownik.Nazwisko, fraza, CompareOptions.IgnoreCase) < 0)
                    continue;

                int indeks = tabela.Rows.Add(pracownik.Id, pracownik.Imie, pracownik.Nazwisko, pracownik.Dzial);
                var wiersz = tabela.Rows[indeks];
                wiersz.Tag = pracownik;
                if (pracownik.Id == zaznaczoneId)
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
                licznik.Text += pracownicy.Count == 0
                    ? "  ·  Brak pracowników w ewidencji."
                    : "  ·  Żaden pracownik nie pasuje do filtrów.";
            }

            UstawDostepnoscPrzyciskow();
        }

        private Pracownik? WybranyPracownik()
        {
            return tabela.SelectedRows.Count == 1 ? tabela.SelectedRows[0].Tag as Pracownik : null;
        }

        private void UstawDostepnoscPrzyciskow()
        {
            bool maZaznaczenie = WybranyPracownik() is not null;
            edytujPrzycisk.Enabled = maZaznaczenie;
            usunPrzycisk.Enabled = maZaznaczenie;
        }

        private void OtworzDialog(Pracownik? pracownik = null)
        {
            if (repozytorium is null)
                return;

            using var dialog = new PracownikDialog(repozytorium, pracownik);
            if (dialog.ShowDialog(this) == DialogResult.OK)
                OdswiezListe(dialog.ZapisaneId);
        }

        private void PotwierdzUsuniecie()
        {
            if (WybranyPracownik() is not Pracownik pracownik)
                return;

            var wynik = MessageBox.Show(this, $"Czy usunąć pracownika: {pracownik.Imie} {pracownik.Nazwisko}?",
                "Usuwanie pracownika", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (wynik == DialogResult.Yes)
                UsunPracownika(pracownik.Id);
        }

        private void UsunPracownika(int id)
        {
            if (repozytorium is null)
                return;

            PokazBlad("");
            try
            {
                bool usunieto = repozytorium.Usun(id);
                OdswiezListe(null);
                if (!usunieto && !odczytNieudany)
                    PokazBlad("Tego pracownika nie ma już w ewidencji.");
            }
            catch (InvalidOperationException blad) when (blad.InnerException is SqliteException)
            {
                PokazBlad(blad.Message);
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException)
            {
                PokazBlad("Nie udało się usunąć pracownika. Spróbuj ponownie.");
            }
        }

        private void PokazBlad(string komunikat)
        {
            bladListy.Text = komunikat;
            bladListy.Visible = komunikat.Length > 0;
        }
    }
}
