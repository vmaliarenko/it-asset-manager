using ITAssetManager.Data;
using ITAssetManager.Forms.Views;
using ITAssetManager.Repositories;

namespace ITAssetManager.Forms
{
    public partial class MainForm : Form
    {
        private Button? aktywnyPrzycisk;
        private UserControl? aktywnyWidok;
        private SprzetRepository? repozytoriumSprzetu;
        private PracownikRepository? repozytoriumPracownikow;
        private PrzydzialRepository? repozytoriumPrzydzialow;
        private ZgloszenieRepository? repozytoriumZgloszen;
        private readonly PanelGlownyView widokPanelu = new();
        private SprzetView? widokSprzetu;
        private PracownicyView? widokPracownikow;
        private PrzydzialyView? widokPrzydzialow;
        private ZgloszeniaView? widokZgloszen;

        public MainForm()
            : this(null, null, null, null)
        {
        }

        internal MainForm(SprzetRepository? repozytoriumSprzetu, PracownikRepository? repozytoriumPracownikow,
            PrzydzialRepository? repozytoriumPrzydzialow, ZgloszenieRepository? repozytoriumZgloszen)
        {
            this.repozytoriumSprzetu = repozytoriumSprzetu;
            this.repozytoriumPracownikow = repozytoriumPracownikow;
            this.repozytoriumPrzydzialow = repozytoriumPrzydzialow;
            this.repozytoriumZgloszen = repozytoriumZgloszen;
            InitializeComponent();

            przyciskPanelGlowny.Click += (_, _) => PokazPanelGlowny();
            przyciskSprzet.Click += (_, _) => PokazSprzet();
            przyciskPracownicy.Click += (_, _) => PokazPracownikow();
            przyciskPrzydzialy.Click += (_, _) => PokazPrzydzialy();
            przyciskZgloszenia.Click += (_, _) => PokazZgloszenia();
            Shown += (_, _) => PokazPanelGlowny();
            PokazSekcje(przyciskPanelGlowny, widokPanelu);
        }

        private void PokazPanelGlowny()
        {
            if (aktywnyWidok != widokPanelu)
                PokazSekcje(przyciskPanelGlowny, widokPanelu);

            widokPanelu.Odswiez(
                repozytoriumSprzetu ??= new SprzetRepository(new DatabaseManager()),
                repozytoriumPracownikow ??= new PracownikRepository(new DatabaseManager()),
                repozytoriumPrzydzialow ??= new PrzydzialRepository(new DatabaseManager()),
                repozytoriumZgloszen ??= new ZgloszenieRepository(new DatabaseManager()));
        }

        private void PokazPracownikow()
        {
            widokPracownikow ??= new PracownicyView(repozytoriumPracownikow ??= new PracownikRepository(new DatabaseManager()));
            if (aktywnyWidok != widokPracownikow)
                PokazSekcje(przyciskPracownicy, widokPracownikow);

            widokPracownikow.Odswiez();
        }

        private void PokazSprzet()
        {
            widokSprzetu ??= new SprzetView(repozytoriumSprzetu ??= new SprzetRepository(new DatabaseManager()));
            if (aktywnyWidok != widokSprzetu)
                PokazSekcje(przyciskSprzet, widokSprzetu);

            widokSprzetu.Odswiez();
        }

        private void PokazPrzydzialy()
        {
            widokPrzydzialow ??= new PrzydzialyView(
                repozytoriumPrzydzialow ??= new PrzydzialRepository(new DatabaseManager()),
                repozytoriumSprzetu ??= new SprzetRepository(new DatabaseManager()),
                repozytoriumPracownikow ??= new PracownikRepository(new DatabaseManager()));
            if (aktywnyWidok != widokPrzydzialow)
                PokazSekcje(przyciskPrzydzialy, widokPrzydzialow);

            widokPrzydzialow.Odswiez();
        }

        private void PokazZgloszenia()
        {
            widokZgloszen ??= new ZgloszeniaView(
                repozytoriumZgloszen ??= new ZgloszenieRepository(new DatabaseManager()),
                repozytoriumSprzetu ??= new SprzetRepository(new DatabaseManager()));
            if (aktywnyWidok != widokZgloszen)
                PokazSekcje(przyciskZgloszenia, widokZgloszen);

            widokZgloszen.Odswiez();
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
                if (aktywnyWidok != widokSprzetu && aktywnyWidok != widokPracownikow &&
                    aktywnyWidok != widokPrzydzialow && aktywnyWidok != widokZgloszen && aktywnyWidok != widokPanelu)
                    aktywnyWidok.Dispose();
            }
            aktywnyWidok = widok;
            widok.Dock = DockStyle.Fill;
            panelTresci.Controls.Add(widok);
            panelTresci.ResumeLayout();
        }
    }
}
