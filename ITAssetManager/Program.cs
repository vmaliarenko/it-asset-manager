using System.Security.Cryptography;
using System.Text;
using ITAssetManager.Data;
using ITAssetManager.Forms;
using Microsoft.Data.Sqlite;

namespace ITAssetManager
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            Mutex? blokada = null;
            bool przejetoBlokade = false;
            try
            {
                try
                {
                    var baza = new DatabaseManager();
                    var skrotSciezki = SHA256.HashData(Encoding.UTF8.GetBytes(baza.SciezkaBazy.ToUpperInvariant()));
                    // Ta sama ścieżka bazy oznacza tę samą blokadę także w innej sesji Windows.
                    blokada = new Mutex(false, $@"Global\ITAssetManager-{Convert.ToHexString(skrotSciezki)}");
                    przejetoBlokade = PrzejmijBlokade(blokada);
                    if (!przejetoBlokade)
                    {
                        MessageBox.Show("Aplikacja IT Asset Manager jest już uruchomiona.", "IT Asset Manager",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    baza.Inicjalizuj();
                }
                catch (Exception blad) when (blad is IOException or UnauthorizedAccessException or SqliteException)
                {
                    MessageBox.Show(
                        $"Nie udało się przygotować lokalnej bazy danych.\n\nSzczegóły: {blad.Message}",
                        "Błąd bazy danych",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                Application.Run(new MainForm());
            }
            finally
            {
                if (przejetoBlokade)
                    blokada!.ReleaseMutex();
                blokada?.Dispose();
            }
        }

        private static bool PrzejmijBlokade(Mutex blokada)
        {
            try
            {
                return blokada.WaitOne(0);
            }
            catch (AbandonedMutexException)
            {
                // Po awaryjnym zamknięciu poprzedniej instancji Windows przekazuje blokadę temu wątkowi.
                return true;
            }
        }
    }
}
