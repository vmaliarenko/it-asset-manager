using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms.Views
{
    public partial class PanelGlownyView : UserControl
    {
        private static readonly CultureInfo KulturaPolska = CultureInfo.GetCultureInfo("pl-PL");

        public PanelGlownyView()
        {
            InitializeComponent();
        }

        internal void Odswiez(SprzetRepository repozytoriumSprzetu, PracownikRepository repozytoriumPracownikow,
            PrzydzialRepository repozytoriumPrzydzialow, ZgloszenieRepository repozytoriumZgloszen)
        {
            tabela.Rows.Clear();
            try
            {
                var sprzety = repozytoriumSprzetu.PobierzWszystkie().ToDictionary(sprzet => sprzet.Id);
                var pracownicy = repozytoriumPracownikow.PobierzWszystkich();
                var przydzialy = repozytoriumPrzydzialow.PobierzAktywne();
                var zgloszenia = repozytoriumZgloszen.PobierzWszystkie();

                liczbaCalosc.Text = sprzety.Count.ToString(KulturaPolska);
                liczbaDostepny.Text = sprzety.Values.Count(sprzet => sprzet.Status == StatusSprzetu.Dostepny).ToString(KulturaPolska);
                liczbaPrzydzielony.Text = sprzety.Values.Count(sprzet => sprzet.Status == StatusSprzetu.Przydzielony).ToString(KulturaPolska);
                liczbaSerwis.Text = sprzety.Values.Count(sprzet => sprzet.Status == StatusSprzetu.WSerwisie).ToString(KulturaPolska);
                liczbaPracownicy.Text = pracownicy.Count.ToString(KulturaPolska);
                liczbaAktywne.Text = przydzialy.Count.ToString(KulturaPolska);
                liczbaOtwarte.Text = zgloszenia.Count(zgloszenie => zgloszenie.Status == StatusZgloszenia.Otwarte).ToString(KulturaPolska);
                liczbaWToku.Text = zgloszenia.Count(zgloszenie => zgloszenie.Status == StatusZgloszenia.WTrakcie).ToString(KulturaPolska);

                // Repozytorium zwraca zgłoszenia od najnowszego, a przy tej samej dacie według malejącego ID.
                foreach (var zgloszenie in zgloszenia.Take(5))
                {
                    var sprzet = sprzety.GetValueOrDefault(zgloszenie.SprzetId);
                    string nazwa = sprzet?.Nazwa ?? "Nieznany sprzęt";
                    string numer = sprzet?.NumerSeryjny ?? "—";
                    string status = zgloszenie.Status switch
                    {
                        StatusZgloszenia.Otwarte => "Otwarte",
                        StatusZgloszenia.WTrakcie => "W trakcie",
                        StatusZgloszenia.Zamkniete => "Zamknięte",
                        _ => "Nieznany"
                    };
                    int indeks = tabela.Rows.Add(nazwa, numer, zgloszenie.Opis,
                        zgloszenie.DataZgloszenia.ToString("dd.MM.yyyy HH:mm", KulturaPolska), status);
                    var wiersz = tabela.Rows[indeks];
                    wiersz.Cells[kolumnaSprzet.Index].ToolTipText = nazwa;
                    wiersz.Cells[kolumnaNumer.Index].ToolTipText = numer;
                    wiersz.Cells[kolumnaOpis.Index].ToolTipText = zgloszenie.Opis;
                }

                tabela.ClearSelection();
                komunikat.ForeColor = Color.FromArgb(69, 84, 105);
                komunikat.Text = zgloszenia.Count == 0 ? "Brak zgłoszeń serwisowych." : "";
                komunikat.Visible = zgloszenia.Count == 0;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException
                or ArgumentException or FormatException or OverflowException)
            {
                liczbaCalosc.Text = liczbaDostepny.Text = liczbaPrzydzielony.Text = liczbaSerwis.Text = "—";
                liczbaPracownicy.Text = liczbaAktywne.Text = liczbaOtwarte.Text = liczbaWToku.Text = "—";
                tabela.Rows.Clear();
                komunikat.ForeColor = Color.FromArgb(158, 36, 44);
                komunikat.Text = "Nie udało się wczytać podsumowania. Otwórz ponownie Panel główny, aby spróbować jeszcze raz.";
                komunikat.Visible = true;
            }
        }
    }
}
