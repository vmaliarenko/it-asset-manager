namespace ITAssetManager.Models
{
    public class Laptop : Sprzet
    {
        public string Procesor { get; }
        public int RamGB { get; }

        public Laptop(string nazwa, string numerSeryjny, string procesor, int ramGB,
            StatusSprzetu status = StatusSprzetu.Dostepny, int id = 0)
            : base(nazwa, numerSeryjny, status, id)
        {
            if (string.IsNullOrWhiteSpace(procesor))
                throw new ArgumentException("Nazwa procesora jest wymagana.", nameof(procesor));

            if (ramGB <= 0)
                throw new ArgumentOutOfRangeException(nameof(ramGB), "Pojemność pamięci RAM musi być dodatnia.");

            Procesor = procesor.Trim();
            RamGB = ramGB;
        }

        public override string PobierzOpis()
        {
            return $"Laptop {Nazwa} (nr seryjny {NumerSeryjny}) — procesor {Procesor}, {RamGB} GB RAM.";
        }
    }
}
