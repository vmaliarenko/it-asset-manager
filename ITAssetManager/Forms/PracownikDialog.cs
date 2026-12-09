using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;

namespace ITAssetManager.Forms
{
    public partial class PracownikDialog : Form
    {
        private readonly PracownikRepository? repozytorium;
        private readonly Pracownik? edytowanyPracownik;

        internal int? ZapisaneId { get; private set; }

        public PracownikDialog()
        {
            InitializeComponent();
        }

        internal PracownikDialog(PracownikRepository repozytorium, Pracownik? pracownik) : this()
        {
            this.repozytorium = repozytorium;
            edytowanyPracownik = pracownik;
            if (pracownik is not null)
            {
                Text = "Edytuj pracownika";
                naglowek.Text = Text;
                imiePole.Text = pracownik.Imie;
                nazwiskoPole.Text = pracownik.Nazwisko;
                dzialPole.Text = pracownik.Dzial;
            }

            zapiszPrzycisk.Click += (_, _) => Zapisz();
        }

        private void Zapisz()
        {
            if (repozytorium is null)
                return;

            komunikat.Text = "";
            try
            {
                var pracownik = new Pracownik(imiePole.Text, nazwiskoPole.Text, dzialPole.Text, edytowanyPracownik?.Id ?? 0);
                if (edytowanyPracownik is null)
                {
                    ZapisaneId = repozytorium.Dodaj(pracownik);
                }
                else if (repozytorium.Aktualizuj(pracownik))
                {
                    ZapisaneId = pracownik.Id;
                }
                else
                {
                    komunikat.Text = "Tego pracownika nie ma już w ewidencji.";
                    return;
                }

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException blad)
            {
                komunikat.Text = blad.ParamName switch
                {
                    "imie" => "Wpisz imię pracownika.",
                    "nazwisko" => "Wpisz nazwisko pracownika.",
                    "dzial" => "Wpisz nazwę działu.",
                    _ => "Sprawdź dane pracownika."
                };
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException)
            {
                komunikat.Text = "Nie udało się zapisać pracownika. Spróbuj ponownie.";
            }
        }
    }
}
