using System.Globalization;
using ITAssetManager.Models;
using ITAssetManager.Repositories;
using Microsoft.Data.Sqlite;
using Monitor = ITAssetManager.Models.Monitor;

namespace ITAssetManager.Forms
{
    public partial class SprzetDialog : Form
    {
        private readonly SprzetRepository? repozytorium;
        private readonly Sprzet? edytowanySprzet;

        internal int? ZapisaneId { get; private set; }

        public SprzetDialog()
        {
            InitializeComponent();
            typPole.Items.AddRange([nameof(Laptop), nameof(Monitor), nameof(Akcesorium)]);
            typPole.SelectedIndexChanged += (_, _) => PokazPolaTypu();
            typPole.SelectedIndex = 0;
        }

        internal SprzetDialog(SprzetRepository repozytorium, Sprzet? sprzet) : this()
        {
            this.repozytorium = repozytorium;
            edytowanySprzet = sprzet;
            if (sprzet is not null)
            {
                Text = "Edytuj sprzęt";
                naglowek.Text = Text;
                typPole.SelectedItem = sprzet.GetType().Name;
                typPole.Enabled = false;
                nazwaPole.Text = sprzet.Nazwa;
                numerPole.Text = sprzet.NumerSeryjny;

                switch (sprzet)
                {
                    case Laptop laptop:
                        procesorPole.Text = laptop.Procesor;
                        ramPole.Value = laptop.RamGB;
                        break;
                    case Monitor monitor:
                        przekatnaPole.Text = monitor.Przekatna.ToString(CultureInfo.CurrentCulture);
                        break;
                    case Akcesorium akcesorium:
                        rodzajPole.Text = akcesorium.Rodzaj;
                        break;
                }
            }

            zapiszPrzycisk.Click += (_, _) => Zapisz();
        }

        private void PokazPolaTypu()
        {
            formularz.SuspendLayout();
            try
            {
                procesorEtykieta.Visible = procesorPole.Visible = typPole.Text == nameof(Laptop);
                ramEtykieta.Visible = ramPole.Visible = typPole.Text == nameof(Laptop);
                przekatnaEtykieta.Visible = przekatnaPole.Visible = typPole.Text == nameof(Monitor);
                rodzajEtykieta.Visible = rodzajPole.Visible = typPole.Text == nameof(Akcesorium);
            }
            finally
            {
                formularz.ResumeLayout();
            }
        }

        private void Zapisz()
        {
            if (repozytorium is null)
                return;

            komunikat.Text = "";
            try
            {
                var sprzet = UtworzSprzet();
                if (edytowanySprzet is null)
                {
                    ZapisaneId = repozytorium.Dodaj(sprzet);
                }
                else if (repozytorium.Aktualizuj(sprzet))
                {
                    ZapisaneId = sprzet.Id;
                }
                else
                {
                    komunikat.Text = "Tego sprzętu nie ma już w ewidencji.";
                    return;
                }

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException blad)
            {
                komunikat.Text = blad.ParamName switch
                {
                    "nazwa" => "Wpisz nazwę sprzętu.",
                    "numerSeryjny" => "Wpisz numer seryjny.",
                    "procesor" => "Wpisz nazwę procesora.",
                    "ramGB" => "Podaj dodatnią pojemność pamięci RAM.",
                    "przekatna" => "Podaj dodatnią przekątną ekranu.",
                    "rodzaj" => "Wpisz rodzaj akcesorium.",
                    _ => "Sprawdź dane sprzętu."
                };
            }
            catch (FormatException)
            {
                komunikat.Text = $"Wpisz przekątną ekranu w calach, np. {27.5m}.";
                przekatnaPole.Focus();
            }
            catch (InvalidOperationException blad) when (blad.InnerException is SqliteException)
            {
                komunikat.Text = blad.Message;
            }
            catch (Exception blad) when (blad is SqliteException or IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                komunikat.Text = "Nie udało się zapisać sprzętu. Sprawdź dane i spróbuj ponownie.";
            }
        }

        private Sprzet UtworzSprzet()
        {
            int id = edytowanySprzet?.Id ?? 0;
            var status = edytowanySprzet?.Status ?? StatusSprzetu.Dostepny;

            return typPole.Text switch
            {
                nameof(Laptop) => new Laptop(nazwaPole.Text, numerPole.Text, procesorPole.Text, (int)ramPole.Value, status, id),
                nameof(Monitor) => new Monitor(nazwaPole.Text, numerPole.Text, OdczytajPrzekatna(), status, id),
                nameof(Akcesorium) => new Akcesorium(nazwaPole.Text, numerPole.Text, rodzajPole.Text, status, id),
                _ => throw new ArgumentException("Wybierz typ sprzętu.")
            };
        }

        private decimal OdczytajPrzekatna()
        {
            const NumberStyles styl = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
            if (!decimal.TryParse(przekatnaPole.Text, styl, CultureInfo.CurrentCulture, out decimal przekatna))
                throw new FormatException();

            return przekatna;
        }
    }
}
