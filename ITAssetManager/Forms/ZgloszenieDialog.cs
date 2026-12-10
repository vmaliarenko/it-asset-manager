using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms
{
    public partial class ZgloszenieDialog : Form
    {
        private readonly ZgloszenieRepository? repozytorium;

        internal int? ZapisaneId { get; private set; }

        public ZgloszenieDialog()
        {
            InitializeComponent();
            zapiszPrzycisk.EnabledChanged += (_, _) => zapiszPrzycisk.BackColor =
                zapiszPrzycisk.Enabled ? Color.FromArgb(32, 83, 153) : Color.FromArgb(232, 238, 246);
            zapiszPrzycisk.Enabled = false;
        }

        internal ZgloszenieDialog(ZgloszenieRepository repozytorium, List<Sprzet> sprzety) : this()
        {
            this.repozytorium = repozytorium;
            sprzetPole.Items.AddRange(sprzety
                .Where(sprzet => sprzet.Status is StatusSprzetu.Dostepny or StatusSprzetu.Przydzielony)
                .Select(sprzet => new PozycjaSprzetu(sprzet.Id, $"{sprzet.Nazwa} — nr seryjny {sprzet.NumerSeryjny}"))
                .ToArray());
            sprzetPole.Enabled = sprzetPole.Items.Count > 0;
            opisPole.Enabled = sprzetPole.Enabled;
            if (!sprzetPole.Enabled)
                komunikat.Text = "Brak sprzętu, który można zgłosić do serwisu.";

            sprzetPole.SelectedIndexChanged += (_, _) => zapiszPrzycisk.Enabled = sprzetPole.SelectedItem is PozycjaSprzetu;
            zapiszPrzycisk.Click += (_, _) => Zapisz();
        }

        private void Zapisz()
        {
            if (repozytorium is null || sprzetPole.SelectedItem is not PozycjaSprzetu sprzet)
                return;

            komunikat.Text = "";
            try
            {
                ZapisaneId = repozytorium.Utworz(sprzet.Id, opisPole.Text, DateTime.Now);
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException blad) when (blad.ParamName == "opis")
            {
                komunikat.Text = "Wpisz opis usterki.";
                opisPole.Focus();
            }
            catch (InvalidOperationException blad)
            {
                komunikat.Text = blad.Message;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException)
            {
                komunikat.Text = "Nie udało się zapisać zgłoszenia. Spróbuj ponownie.";
            }
        }

        private sealed record PozycjaSprzetu(int Id, string Etykieta)
        {
            public override string ToString() => Etykieta;
        }
    }
}
