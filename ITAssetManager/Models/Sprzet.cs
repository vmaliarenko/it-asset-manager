namespace ITAssetManager.Models
{
    public abstract class Sprzet
    {
        public int Id { get; }
        public string Nazwa { get; }
        public string NumerSeryjny { get; }
        public StatusSprzetu Status { get; }

        protected Sprzet(string nazwa, string numerSeryjny, StatusSprzetu status, int id)
        {
            if (string.IsNullOrWhiteSpace(nazwa))
                throw new ArgumentException("Nazwa sprzętu jest wymagana.", nameof(nazwa));

            if (string.IsNullOrWhiteSpace(numerSeryjny))
                throw new ArgumentException("Numer seryjny jest wymagany.", nameof(numerSeryjny));

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status), "Nieprawidłowy status sprzętu.");

            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator nie może być ujemny.");

            Id = id;
            Nazwa = nazwa.Trim();
            NumerSeryjny = numerSeryjny.Trim();
            Status = status;
        }

        public abstract string PobierzOpis();
    }
}
