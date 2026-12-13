using ITAssetManager.Data;
using ITAssetManager.Forms.Views;
using ITAssetManager.Repositories;

namespace ITAssetManager.Forms
{
    public partial class MainForm : Form
    {
        private Button? aktywnyPrzycisk;
        private UserControl? aktywnyWidok;
        private readonly PanelGlownyView widokPanelu = new();
        private SprzetView? widokSprzetu;
        private PracownicyView? widokPracownikow;
        private PrzydzialyView? widokPrzydzialow;
        private ZgloszeniaView? widokZgloszen;

        public MainForm()
        {
            InitializeComponent();
            PokazSekcje(przyciskPanelGlowny, widokPanelu);
        }

        internal MainForm(DatabaseManager baza) : this()
        {
            var repozytoriumSprzetu = new SprzetRepository(baza);
            var repozytoriumPracownikow = new PracownikRepository(baza);
            var repozytoriumPrzydzialow = new PrzydzialRepository(baza);
            var repozytoriumZgloszen = new ZgloszenieRepository(baza);

            przyciskPanelGlowny.Click += PokazPanelGlowny;
            przyciskSprzet.Click += (_, _) => PokazSprzet(repozytoriumSprzetu);
            przyciskPracownicy.Click += (_, _) => PokazPracownikow(repozytoriumPracownikow);
            przyciskPrzydzialy.Click += (_, _) => PokazPrzydzialy(repozytoriumPrzydzialow, repozytoriumSprzetu,
                repozytoriumPracownikow);
            przyciskZgloszenia.Click += (_, _) => PokazZgloszenia(repozytoriumZgloszen, repozytoriumSprzetu);
            Shown += PokazPanelGlowny;

            void PokazPanelGlowny(object? nadawca, EventArgs argumenty)
            {
                if (aktywnyWidok != widokPanelu)
                    PokazSekcje(przyciskPanelGlowny, widokPanelu);

                widokPanelu.Odswiez(repozytoriumSprzetu, repozytoriumPracownikow, repozytoriumPrzydzialow,
                    repozytoriumZgloszen);
            }
        }

        private void PokazPracownikow(PracownikRepository repozytorium)
        {
            widokPracownikow ??= new PracownicyView(repozytorium);
            if (aktywnyWidok != widokPracownikow)
                PokazSekcje(przyciskPracownicy, widokPracownikow);

            widokPracownikow.Odswiez();
        }

        private void PokazSprzet(SprzetRepository repozytorium)
        {
            widokSprzetu ??= new SprzetView(repozytorium);
            if (aktywnyWidok != widokSprzetu)
                PokazSekcje(przyciskSprzet, widokSprzetu);

            widokSprzetu.Odswiez();
        }

        private void PokazPrzydzialy(PrzydzialRepository repozytoriumPrzydzialow, SprzetRepository repozytoriumSprzetu,
            PracownikRepository repozytoriumPracownikow)
        {
            widokPrzydzialow ??= new PrzydzialyView(repozytoriumPrzydzialow, repozytoriumSprzetu, repozytoriumPracownikow);
            if (aktywnyWidok != widokPrzydzialow)
                PokazSekcje(przyciskPrzydzialy, widokPrzydzialow);

            widokPrzydzialow.Odswiez();
        }

        private void PokazZgloszenia(ZgloszenieRepository repozytoriumZgloszen, SprzetRepository repozytoriumSprzetu)
        {
            widokZgloszen ??= new ZgloszeniaView(repozytoriumZgloszen, repozytoriumSprzetu);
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
                panelTresci.Controls.Remove(aktywnyWidok);

            aktywnyWidok = widok;
            widok.Dock = DockStyle.Fill;
            panelTresci.Controls.Add(widok);
            panelTresci.ResumeLayout();
        }
    }
}
