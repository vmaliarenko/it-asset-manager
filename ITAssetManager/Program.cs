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

            try
            {
                new DatabaseManager().Inicjalizuj();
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
    }
}
