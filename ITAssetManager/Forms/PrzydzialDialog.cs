using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms
{
    public partial class PrzydzialDialog : Form
    {
        private readonly PrzydzialRepository? repozytorium;

        internal int? ZapisaneId { get; private set; }

        public PrzydzialDialog()
        {
            InitializeComponent();
            przydzielPrzycisk.EnabledChanged += (_, _) => przydzielPrzycisk.BackColor =
                przydzielPrzycisk.Enabled ? Color.FromArgb(32, 83, 153) : Color.FromArgb(232, 238, 246);
            przydzielPrzycisk.Enabled = false;
        }

        internal PrzydzialDialog(PrzydzialRepository repozytorium, List<Sprzet> sprzety, List<Pracownik> pracownicy)
            : this()
        {
            this.repozytorium = repozytorium;
            sprzetPole.Items.AddRange(sprzety
                .Where(sprzet => sprzet.Status == StatusSprzetu.Dostepny)
                .Select(sprzet => new PozycjaWyboru(sprzet.Id, $"{sprzet.Nazwa} — nr seryjny {sprzet.NumerSeryjny}"))
                .ToArray());
            pracownikPole.Items.AddRange(pracownicy
                .Select(pracownik => new PozycjaWyboru(pracownik.Id,
                    $"#{pracownik.Id} · {pracownik.Imie} {pracownik.Nazwisko} — {pracownik.Dzial}"))
                .ToArray());
            sprzetPole.Enabled = sprzetPole.Items.Count > 0;
            pracownikPole.Enabled = pracownikPole.Items.Count > 0;

            if (!sprzetPole.Enabled && !pracownikPole.Enabled)
                komunikat.Text = "Brak dostępnego sprzętu i pracowników. Dodaj pracownika i zapewnij dostępny sprzęt.";
            else if (!sprzetPole.Enabled)
                komunikat.Text = "Brak dostępnego sprzętu do przydzielenia.";
            else if (!pracownikPole.Enabled)
                komunikat.Text = "Brak pracowników w ewidencji. Najpierw dodaj pracownika.";

            sprzetPole.SelectedIndexChanged += (_, _) => UstawDostepnoscPrzycisku();
            pracownikPole.SelectedIndexChanged += (_, _) => UstawDostepnoscPrzycisku();
            przydzielPrzycisk.Click += (_, _) => Przydziel();
        }

        private void UstawDostepnoscPrzycisku()
        {
            przydzielPrzycisk.Enabled = sprzetPole.SelectedItem is PozycjaWyboru && pracownikPole.SelectedItem is PozycjaWyboru;
        }

        private void Przydziel()
        {
            if (repozytorium is null || sprzetPole.SelectedItem is not PozycjaWyboru sprzet
                || pracownikPole.SelectedItem is not PozycjaWyboru pracownik)
                return;

            try
            {
                ZapisaneId = repozytorium.Przydziel(sprzet.Id, pracownik.Id, DateTime.Now);
                DialogResult = DialogResult.OK;
            }
            catch (InvalidOperationException blad)
            {
                komunikat.Text = blad.Message;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException)
            {
                komunikat.Text = "Nie udało się przydzielić sprzętu. Spróbuj ponownie.";
            }
        }

        private sealed record PozycjaWyboru(int Id, string Etykieta)
        {
            public override string ToString() => Etykieta;
        }
    }
}
