namespace ITAssetManager.Models
{
    public class ZgloszenieSerwisowe
    {
        public int Id { get; }
        public int SprzetId { get; }
        public string Opis { get; }
        public DateTime DataZgloszenia { get; }
        public DateTime? DataZakonczenia { get; private set; }
        public StatusZgloszenia Status { get; private set; }

        public ZgloszenieSerwisowe(int sprzetId, string opis, DateTime dataZgloszenia,
            StatusZgloszenia status = StatusZgloszenia.Otwarte, DateTime? dataZakonczenia = null, int id = 0)
        {
            if (sprzetId <= 0)
                throw new ArgumentOutOfRangeException(nameof(sprzetId), "Identyfikator sprzętu musi być dodatni.");

            if (string.IsNullOrWhiteSpace(opis))
                throw new ArgumentException("Opis zgłoszenia jest wymagany.", nameof(opis));

            if (dataZgloszenia == default)
                throw new ArgumentException("Data zgłoszenia jest wymagana.", nameof(dataZgloszenia));

            if (!Enum.IsDefined(status))
                throw new ArgumentOutOfRangeException(nameof(status), "Nieprawidłowy status zgłoszenia.");

            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator nie może być ujemny.");

            if ((status == StatusZgloszenia.Zamkniete) != dataZakonczenia.HasValue)
                throw new ArgumentException("Data zakończenia jest wymagana dla zamkniętego zgłoszenia i dozwolona tylko w tym przypadku.",
                    nameof(dataZakonczenia));

            if (dataZakonczenia < dataZgloszenia)
                throw new ArgumentOutOfRangeException(nameof(dataZakonczenia), "Data zakończenia nie może być wcześniejsza niż data zgłoszenia.");

            Id = id;
            SprzetId = sprzetId;
            Opis = opis.Trim();
            DataZgloszenia = dataZgloszenia;
            Status = status;
            DataZakonczenia = dataZakonczenia;
        }

        public void Zamknij(DateTime dataZakonczenia)
        {
            if (Status == StatusZgloszenia.Zamkniete)
                throw new InvalidOperationException("Zgłoszenie zostało już zamknięte.");

            if (dataZakonczenia < DataZgloszenia)
                throw new ArgumentOutOfRangeException(nameof(dataZakonczenia), "Data zakończenia nie może być wcześniejsza niż data zgłoszenia.");

            DataZakonczenia = dataZakonczenia;
            Status = StatusZgloszenia.Zamkniete;
        }
    }
}
