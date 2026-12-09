namespace ITAssetManager.Models
{
    public class Pracownik
    {
        public int Id { get; }
        public string Imie { get; }
        public string Nazwisko { get; }
        public string Dzial { get; }

        public Pracownik(string imie, string nazwisko, string dzial, int id = 0)
        {
            if (string.IsNullOrWhiteSpace(imie))
                throw new ArgumentException("Imię pracownika jest wymagane.", nameof(imie));

            if (string.IsNullOrWhiteSpace(nazwisko))
                throw new ArgumentException("Nazwisko pracownika jest wymagane.", nameof(nazwisko));

            if (string.IsNullOrWhiteSpace(dzial))
                throw new ArgumentException("Nazwa działu jest wymagana.", nameof(dzial));

            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator nie może być ujemny.");

            Id = id;
            Imie = imie.Trim();
            Nazwisko = nazwisko.Trim();
            Dzial = dzial.Trim();
        }
    }
}
