using ITAssetManager.Data;
using ITAssetManager.Forms.Views;
using ITAssetManager.Repositories;

namespace ITAssetManager.Forms
{
    public partial class MainForm : Form
    {
        private Button? aktywnyPrzycisk;
        private UserControl? aktywnyWidok;
        private readonly SprzetRepository? repozytoriumSprzetu;
        private SprzetView? widokSprzetu;

        public MainForm()
            : this(null)
        {
        }

        internal MainForm(SprzetRepository? repozytoriumSprzetu)
        {
            this.repozytoriumSprzetu = repozytoriumSprzetu;
            InitializeComponent();

            przyciskPanelGlowny.Click += (_, _) => PokazSekcje(przyciskPanelGlowny, new PanelGlownyView());
            przyciskSprzet.Click += (_, _) => PokazSprzet();
            przyciskPracownicy.Click += (_, _) => PokazSekcje(przyciskPracownicy, new PracownicyView());
            przyciskPrzydzialy.Click += (_, _) => PokazSekcje(przyciskPrzydzialy, new PrzydzialyView());
            przyciskZgloszenia.Click += (_, _) => PokazSekcje(przyciskZgloszenia, new ZgloszeniaView());
            PokazSekcje(przyciskPanelGlowny, new PanelGlownyView());
        }

        private void PokazSprzet()
        {
            widokSprzetu ??= new SprzetView(repozytoriumSprzetu ?? new SprzetRepository(new DatabaseManager()));
            if (aktywnyWidok != widokSprzetu)
                PokazSekcje(przyciskSprzet, widokSprzetu);

            widokSprzetu.Odswiez();
        }

        private void PokazSekcje(Button przycisk, UserControl widok)
        {
            if (aktywnyPrzycisk is not null)
            {
                aktywnyPrzycisk.BackColor = Color.FromArgb(17, 29, 49);
                aktywnyPrzycisk.AccessibleDescription = null;
            }

            aktywnyPrzycisk = przycisk;
            przycisk.BackColor = Color.FromArgb(32, 83, 153);
            przycisk.AccessibleDescription = "Bieżąca sekcja";

            panelTresci.SuspendLayout();
            if (aktywnyWidok is not null)
            {
                panelTresci.Controls.Remove(aktywnyWidok);
                if (aktywnyWidok != widokSprzetu)
                    aktywnyWidok.Dispose();
            }
            aktywnyWidok = widok;
            widok.Dock = DockStyle.Fill;
            panelTresci.Controls.Add(widok);
            panelTresci.ResumeLayout();
        }
    }
}
