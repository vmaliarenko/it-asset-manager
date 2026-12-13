using System.Security.Principal;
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

            string nazwaBlokady;
            using (var uzytkownik = WindowsIdentity.GetCurrent())
                nazwaBlokady = $@"Global\ITAssetManager-University-{uzytkownik.User}";

            var blokada = new Mutex(false, nazwaBlokady, out bool pierwszaInstancja);
            if (!pierwszaInstancja)
            {
                blokada.Dispose();
                MessageBox.Show("Aplikacja IT Asset Manager jest już uruchomiona.", "IT Asset Manager",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (blokada)
            {
                DatabaseManager baza;
                try
                {
                    baza = new DatabaseManager();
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

                Application.Run(new MainForm(baza));
            }
        }
    }
}
