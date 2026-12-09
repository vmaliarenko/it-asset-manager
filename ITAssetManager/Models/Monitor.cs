namespace ITAssetManager.Models
{
    public class Monitor : Sprzet
    {
        public decimal Przekatna { get; }

        public Monitor(string nazwa, string numerSeryjny, decimal przekatna,
            StatusSprzetu status = StatusSprzetu.Dostepny, int id = 0)
            : base(nazwa, numerSeryjny, status, id)
        {
            if (przekatna <= 0)
                throw new ArgumentOutOfRangeException(nameof(przekatna), "Przekątna ekranu musi być dodatnia.");

            Przekatna = przekatna;
        }

        public override string PobierzOpis()
        {
            return $"Monitor {Nazwa} (nr seryjny {NumerSeryjny}) — przekątna ekranu {Przekatna} cali.";
        }
    }
}
