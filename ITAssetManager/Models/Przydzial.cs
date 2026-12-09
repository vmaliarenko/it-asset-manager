namespace ITAssetManager.Models
{
    public class Przydzial
    {
        public int Id { get; }
        public int SprzetId { get; }
        public int PracownikId { get; }
        public DateTime DataPrzydzialu { get; }
        public DateTime? DataZwrotu { get; private set; }

        public Przydzial(int sprzetId, int pracownikId, DateTime dataPrzydzialu,
            DateTime? dataZwrotu = null, int id = 0)
        {
            if (sprzetId <= 0)
                throw new ArgumentOutOfRangeException(nameof(sprzetId), "Identyfikator sprzętu musi być dodatni.");

            if (pracownikId <= 0)
                throw new ArgumentOutOfRangeException(nameof(pracownikId), "Identyfikator pracownika musi być dodatni.");

            if (dataPrzydzialu == default)
                throw new ArgumentException("Data przydziału jest wymagana.", nameof(dataPrzydzialu));

            if (id < 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Identyfikator nie może być ujemny.");

            Id = id;
            SprzetId = sprzetId;
            PracownikId = pracownikId;
            DataPrzydzialu = dataPrzydzialu;

            if (dataZwrotu.HasValue)
                ZarejestrujZwrot(dataZwrotu.Value);
        }

        public void ZarejestrujZwrot(DateTime dataZwrotu)
        {
            if (DataZwrotu.HasValue)
                throw new InvalidOperationException("Zwrot sprzętu został już zarejestrowany.");

            if (dataZwrotu < DataPrzydzialu)
                throw new ArgumentOutOfRangeException(nameof(dataZwrotu), "Data zwrotu nie może być wcześniejsza niż data przydziału.");

            DataZwrotu = dataZwrotu;
        }
    }
}
