namespace ITAssetManager.Models
{
    public class Monitor : Sprzet
    {
        internal const int MinimalnaPrzekatna = 1;
        internal const int MaksymalnaPrzekatna = 200;
        internal const string KomunikatPrzekatnej = "Podaj przekątną ekranu od 1 do 200 cali.";

        public decimal Przekatna { get; }

        public Monitor(string nazwa, string numerSeryjny, decimal przekatna,
            StatusSprzetu status = StatusSprzetu.Dostepny, int id = 0)
            : this(nazwa, numerSeryjny, przekatna, status, id, zBazy: false)
        {
        }

        internal Monitor(string nazwa, string numerSeryjny, decimal przekatna,
            StatusSprzetu status, int id, bool zBazy)
            : base(nazwa, numerSeryjny, status, id)
        {
            // Starsze rekordy można otworzyć i poprawić
            if (przekatna <= 0 || (!zBazy && !CzyPoprawnaPrzekatna(przekatna)))
                throw new ArgumentOutOfRangeException(nameof(przekatna), KomunikatPrzekatnej);

            Przekatna = przekatna;
        }

        internal static bool CzyPoprawnaPrzekatna(decimal przekatna)
        {
            return przekatna >= MinimalnaPrzekatna && przekatna <= MaksymalnaPrzekatna;
        }

        public override string PobierzOpis()
        {
            return $"Monitor {Nazwa} (nr seryjny {NumerSeryjny}) — przekątna ekranu {Przekatna} cali.";
        }
    }
}
