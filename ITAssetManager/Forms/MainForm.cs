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
        private readonly PracownikRepository? repozytoriumPracownikow;
        private SprzetView? widokSprzetu;
        private PracownicyView? widokPracownikow;

        public MainForm()
            : this(null, null)
        {
        }

        internal MainForm(SprzetRepository? repozytoriumSprzetu, PracownikRepository? repozytoriumPracownikow)
        {
            this.repozytoriumSprzetu = repozytoriumSprzetu;
            this.repozytoriumPracownikow = repozytoriumPracownikow;
            InitializeComponent();

            przyciskPanelGlowny.Click += (_, _) => PokazSekcje(przyciskPanelGlowny, new PanelGlownyView());
            przyciskSprzet.Click += (_, _) => PokazSprzet();
            przyciskPracownicy.Click += (_, _) => PokazPracownikow();
            przyciskPrzydzialy.Click += (_, _) => PokazSekcje(przyciskPrzydzialy, new PrzydzialyView());
            przyciskZgloszenia.Click += (_, _) => PokazSekcje(przyciskZgloszenia, new ZgloszeniaView());
            PokazSekcje(przyciskPanelGlowny, new PanelGlownyView());
        }

        private void PokazPracownikow()
        {
            widokPracownikow ??= new PracownicyView(repozytoriumPracownikow ?? new PracownikRepository(new DatabaseManager()));
            if (aktywnyWidok != widokPracownikow)
                PokazSekcje(przyciskPracownicy, widokPracownikow);

            widokPracownikow.Odswiez();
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
                if (aktywnyWidok != widokSprzetu && aktywnyWidok != widokPracownikow)
                    aktywnyWidok.Dispose();
            }
            aktywnyWidok = widok;
            widok.Dock = DockStyle.Fill;
            panelTresci.Controls.Add(widok);
            panelTresci.ResumeLayout();
        }
    }
}
