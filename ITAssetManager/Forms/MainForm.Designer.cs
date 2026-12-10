namespace ITAssetManager.Forms
{
    partial class MainForm
    {
        private TableLayoutPanel ukladOkna;
        private TableLayoutPanel pasekBoczny;
        private Label nazwaAplikacji;
        private Label podtytulAplikacji;
        private Panel panelTresci;
        private Button przyciskPanelGlowny;
        private Button przyciskSprzet;
        private Button przyciskPracownicy;
        private Button przyciskPrzydzialy;
        private Button przyciskZgloszenia;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                widokPanelu.Dispose();
                widokSprzetu?.Dispose();
                widokPracownikow?.Dispose();
                widokPrzydzialow?.Dispose();
                widokZgloszen?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            ukladOkna = new TableLayoutPanel();
            pasekBoczny = new TableLayoutPanel();
            nazwaAplikacji = new Label();
            podtytulAplikacji = new Label();
            panelTresci = new Panel();
            przyciskPanelGlowny = new Button();
            przyciskSprzet = new Button();
            przyciskPracownicy = new Button();
            przyciskPrzydzialy = new Button();
            przyciskZgloszenia = new Button();
            ukladOkna.SuspendLayout();
            pasekBoczny.SuspendLayout();
            SuspendLayout();

            ukladOkna.ColumnCount = 2;
            ukladOkna.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248F));
            ukladOkna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            ukladOkna.Controls.Add(pasekBoczny, 0, 0);
            ukladOkna.Controls.Add(panelTresci, 1, 0);
            ukladOkna.Dock = DockStyle.Fill;
            ukladOkna.Name = "ukladOkna";
            ukladOkna.RowCount = 1;
            ukladOkna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pasekBoczny.AutoScroll = true;
            pasekBoczny.BackColor = Color.FromArgb(17, 29, 49);
            pasekBoczny.ColumnCount = 1;
            pasekBoczny.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pasekBoczny.Controls.Add(nazwaAplikacji, 0, 0);
            pasekBoczny.Controls.Add(podtytulAplikacji, 0, 1);
            pasekBoczny.Controls.Add(przyciskPanelGlowny, 0, 2);
            pasekBoczny.Controls.Add(przyciskSprzet, 0, 3);
            pasekBoczny.Controls.Add(przyciskPracownicy, 0, 4);
            pasekBoczny.Controls.Add(przyciskPrzydzialy, 0, 5);
            pasekBoczny.Controls.Add(przyciskZgloszenia, 0, 6);
            pasekBoczny.Dock = DockStyle.Fill;
            pasekBoczny.Margin = Padding.Empty;
            pasekBoczny.Name = "pasekBoczny";
            pasekBoczny.Padding = new Padding(16, 24, 16, 16);
            pasekBoczny.RowCount = 8;
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            pasekBoczny.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            nazwaAplikacji.Dock = DockStyle.Fill;
            nazwaAplikacji.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            nazwaAplikacji.ForeColor = Color.White;
            nazwaAplikacji.Margin = new Padding(12, 0, 0, 0);
            nazwaAplikacji.Name = "nazwaAplikacji";
            nazwaAplikacji.Text = "IT Asset Manager";
            nazwaAplikacji.TextAlign = ContentAlignment.MiddleLeft;

            podtytulAplikacji.Dock = DockStyle.Fill;
            podtytulAplikacji.ForeColor = Color.FromArgb(180, 195, 216);
            podtytulAplikacji.Margin = new Padding(12, 3, 0, 0);
            podtytulAplikacji.Name = "podtytulAplikacji";
            podtytulAplikacji.Text = "Ewidencja wyposażenia IT";

            przyciskPanelGlowny.AccessibleRole = AccessibleRole.PushButton;
            przyciskPanelGlowny.BackColor = Color.FromArgb(17, 29, 49);
            przyciskPanelGlowny.Dock = DockStyle.Fill;
            przyciskPanelGlowny.FlatAppearance.BorderSize = 0;
            przyciskPanelGlowny.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 65, 92);
            przyciskPanelGlowny.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 54, 80);
            przyciskPanelGlowny.FlatStyle = FlatStyle.Flat;
            przyciskPanelGlowny.ForeColor = Color.White;
            przyciskPanelGlowny.Margin = new Padding(0, 0, 0, 6);
            przyciskPanelGlowny.Name = "przyciskPanelGlowny";
            przyciskPanelGlowny.Padding = new Padding(12, 0, 4, 0);
            przyciskPanelGlowny.TabIndex = 0;
            przyciskPanelGlowny.Text = "Panel główny";
            przyciskPanelGlowny.TextAlign = ContentAlignment.MiddleLeft;
            przyciskPanelGlowny.UseVisualStyleBackColor = false;

            przyciskSprzet.AccessibleRole = AccessibleRole.PushButton;
            przyciskSprzet.BackColor = Color.FromArgb(17, 29, 49);
            przyciskSprzet.Dock = DockStyle.Fill;
            przyciskSprzet.FlatAppearance.BorderSize = 0;
            przyciskSprzet.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 65, 92);
            przyciskSprzet.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 54, 80);
            przyciskSprzet.FlatStyle = FlatStyle.Flat;
            przyciskSprzet.ForeColor = Color.White;
            przyciskSprzet.Margin = new Padding(0, 0, 0, 6);
            przyciskSprzet.Name = "przyciskSprzet";
            przyciskSprzet.Padding = new Padding(12, 0, 4, 0);
            przyciskSprzet.TabIndex = 1;
            przyciskSprzet.Text = "Sprzęt";
            przyciskSprzet.TextAlign = ContentAlignment.MiddleLeft;
            przyciskSprzet.UseVisualStyleBackColor = false;

            przyciskPracownicy.AccessibleRole = AccessibleRole.PushButton;
            przyciskPracownicy.BackColor = Color.FromArgb(17, 29, 49);
            przyciskPracownicy.Dock = DockStyle.Fill;
            przyciskPracownicy.FlatAppearance.BorderSize = 0;
            przyciskPracownicy.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 65, 92);
            przyciskPracownicy.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 54, 80);
            przyciskPracownicy.FlatStyle = FlatStyle.Flat;
            przyciskPracownicy.ForeColor = Color.White;
            przyciskPracownicy.Margin = new Padding(0, 0, 0, 6);
            przyciskPracownicy.Name = "przyciskPracownicy";
            przyciskPracownicy.Padding = new Padding(12, 0, 4, 0);
            przyciskPracownicy.TabIndex = 2;
            przyciskPracownicy.Text = "Pracownicy";
            przyciskPracownicy.TextAlign = ContentAlignment.MiddleLeft;
            przyciskPracownicy.UseVisualStyleBackColor = false;

            przyciskPrzydzialy.AccessibleRole = AccessibleRole.PushButton;
            przyciskPrzydzialy.BackColor = Color.FromArgb(17, 29, 49);
            przyciskPrzydzialy.Dock = DockStyle.Fill;
            przyciskPrzydzialy.FlatAppearance.BorderSize = 0;
            przyciskPrzydzialy.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 65, 92);
            przyciskPrzydzialy.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 54, 80);
            przyciskPrzydzialy.FlatStyle = FlatStyle.Flat;
            przyciskPrzydzialy.ForeColor = Color.White;
            przyciskPrzydzialy.Margin = new Padding(0, 0, 0, 6);
            przyciskPrzydzialy.Name = "przyciskPrzydzialy";
            przyciskPrzydzialy.Padding = new Padding(12, 0, 4, 0);
            przyciskPrzydzialy.TabIndex = 3;
            przyciskPrzydzialy.Text = "Przydziały";
            przyciskPrzydzialy.TextAlign = ContentAlignment.MiddleLeft;
            przyciskPrzydzialy.UseVisualStyleBackColor = false;

            przyciskZgloszenia.AccessibleRole = AccessibleRole.PushButton;
            przyciskZgloszenia.BackColor = Color.FromArgb(17, 29, 49);
            przyciskZgloszenia.Dock = DockStyle.Fill;
            przyciskZgloszenia.FlatAppearance.BorderSize = 0;
            przyciskZgloszenia.FlatAppearance.MouseDownBackColor = Color.FromArgb(46, 65, 92);
            przyciskZgloszenia.FlatAppearance.MouseOverBackColor = Color.FromArgb(36, 54, 80);
            przyciskZgloszenia.FlatStyle = FlatStyle.Flat;
            przyciskZgloszenia.ForeColor = Color.White;
            przyciskZgloszenia.Margin = new Padding(0, 0, 0, 6);
            przyciskZgloszenia.Name = "przyciskZgloszenia";
            przyciskZgloszenia.Padding = new Padding(12, 0, 4, 0);
            przyciskZgloszenia.TabIndex = 4;
            przyciskZgloszenia.Text = "Zgłoszenia serwisowe";
            przyciskZgloszenia.TextAlign = ContentAlignment.MiddleLeft;
            przyciskZgloszenia.UseVisualStyleBackColor = false;

            panelTresci.BackColor = Color.FromArgb(242, 245, 249);
            panelTresci.Dock = DockStyle.Fill;
            panelTresci.Margin = Padding.Empty;
            panelTresci.Name = "panelTresci";
            panelTresci.TabStop = false;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1080, 660);
            Controls.Add(ukladOkna);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(760, 500);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "IT Asset Manager";
            pasekBoczny.ResumeLayout(false);
            ukladOkna.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
