namespace ITAssetManager.Models
{
    public class Akcesorium : Sprzet
    {
        public string Rodzaj { get; }

        public Akcesorium(string nazwa, string numerSeryjny, string rodzaj,
            StatusSprzetu status = StatusSprzetu.Dostepny, int id = 0)
            : base(nazwa, numerSeryjny, status, id)
        {
            if (string.IsNullOrWhiteSpace(rodzaj))
                throw new ArgumentException("Rodzaj akcesorium jest wymagany.", nameof(rodzaj));

            Rodzaj = rodzaj.Trim();
        }

        public override string PobierzOpis()
        {
            return $"Akcesorium {Nazwa} (nr seryjny {NumerSeryjny}) — rodzaj: {Rodzaj}.";
        }
    }
}
