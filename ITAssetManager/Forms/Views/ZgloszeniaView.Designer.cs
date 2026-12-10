namespace ITAssetManager.Forms.Views
{
    partial class ZgloszeniaView
    {
        private TableLayoutPanel uklad;
        private TableLayoutPanel karta;
        private TableLayoutPanel filtry;
        private FlowLayoutPanel akcje;
        private Label naglowek;
        private Label etykietaSzukania;
        private Label etykietaStatusu;
        private TextBox szukajPole;
        private ComboBox statusFiltr;
        private Button dodajPrzycisk;
        private Button rozpocznijPrzycisk;
        private Button zamknijPrzycisk;
        private DataGridView tabela;
        private DataGridViewTextBoxColumn kolumnaId;
        private DataGridViewTextBoxColumn kolumnaSprzet;
        private DataGridViewTextBoxColumn kolumnaNumer;
        private DataGridViewTextBoxColumn kolumnaOpis;
        private DataGridViewTextBoxColumn kolumnaZgloszenie;
        private DataGridViewTextBoxColumn kolumnaZakonczenie;
        private DataGridViewTextBoxColumn kolumnaStatus;
        private Label licznik;
        private Label bladListy;

        private void InitializeComponent()
        {
            uklad = new TableLayoutPanel();
            karta = new TableLayoutPanel();
            filtry = new TableLayoutPanel();
            akcje = new FlowLayoutPanel();
            naglowek = new Label();
            etykietaSzukania = new Label();
            etykietaStatusu = new Label();
            szukajPole = new TextBox();
            statusFiltr = new ComboBox();
            dodajPrzycisk = new Button();
            rozpocznijPrzycisk = new Button();
            zamknijPrzycisk = new Button();
            tabela = new DataGridView();
            kolumnaId = new DataGridViewTextBoxColumn();
            kolumnaSprzet = new DataGridViewTextBoxColumn();
            kolumnaNumer = new DataGridViewTextBoxColumn();
            kolumnaOpis = new DataGridViewTextBoxColumn();
            kolumnaZgloszenie = new DataGridViewTextBoxColumn();
            kolumnaZakonczenie = new DataGridViewTextBoxColumn();
            kolumnaStatus = new DataGridViewTextBoxColumn();
            licznik = new Label();
            bladListy = new Label();
            ((System.ComponentModel.ISupportInitialize)tabela).BeginInit();
            uklad.SuspendLayout();
            karta.SuspendLayout();
            filtry.SuspendLayout();
            akcje.SuspendLayout();
            SuspendLayout();

            uklad.ColumnCount = 1;
            uklad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uklad.RowCount = 2;
            uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            uklad.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            uklad.Dock = DockStyle.Fill;
            uklad.Controls.Add(naglowek, 0, 0);
            uklad.Controls.Add(karta, 0, 1);

            naglowek.Dock = DockStyle.Fill;
            naglowek.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            naglowek.ForeColor = Color.FromArgb(22, 36, 57);
            naglowek.Margin = new Padding(0, 0, 0, 14);
            naglowek.Text = "Zgłoszenia serwisowe";
            naglowek.TextAlign = ContentAlignment.MiddleLeft;

            karta.BackColor = Color.White;
            karta.ColumnCount = 1;
            karta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            karta.RowCount = 5;
            karta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            karta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            karta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            karta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            karta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            karta.Dock = DockStyle.Fill;
            karta.Margin = Padding.Empty;
            karta.Padding = new Padding(16);
            karta.Controls.Add(filtry, 0, 0);
            karta.Controls.Add(akcje, 0, 1);
            karta.Controls.Add(tabela, 0, 2);
            karta.Controls.Add(licznik, 0, 3);
            karta.Controls.Add(bladListy, 0, 4);

            filtry.AutoSize = true;
            filtry.ColumnCount = 2;
            filtry.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            filtry.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            filtry.RowCount = 2;
            filtry.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filtry.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            filtry.Dock = DockStyle.Top;
            filtry.Margin = new Padding(0, 0, 0, 12);
            filtry.TabIndex = 0;
            filtry.Controls.Add(etykietaSzukania, 0, 0);
            filtry.Controls.Add(etykietaStatusu, 1, 0);
            filtry.Controls.Add(szukajPole, 0, 1);
            filtry.Controls.Add(statusFiltr, 1, 1);

            etykietaSzukania.AutoSize = true;
            etykietaSzukania.Margin = new Padding(0, 0, 0, 4);
            etykietaSzukania.Text = "Sprzęt, numer seryjny lub opis";
            etykietaStatusu.AutoSize = true;
            etykietaStatusu.Margin = new Padding(0, 0, 0, 4);
            etykietaStatusu.Text = "Status zgłoszenia";

            szukajPole.AccessibleName = "Szukaj według sprzętu, numeru seryjnego lub opisu usterki";
            szukajPole.Dock = DockStyle.Top;
            szukajPole.Margin = new Padding(0, 0, 12, 0);
            szukajPole.Name = "szukajPole";
            szukajPole.TabIndex = 0;
            statusFiltr.AccessibleName = "Filtruj według statusu zgłoszenia";
            statusFiltr.Dock = DockStyle.Top;
            statusFiltr.DropDownStyle = ComboBoxStyle.DropDownList;
            statusFiltr.Margin = Padding.Empty;
            statusFiltr.Name = "statusFiltr";
            statusFiltr.TabIndex = 1;

            akcje.AutoSize = true;
            akcje.Dock = DockStyle.Top;
            akcje.Margin = new Padding(0, 0, 0, 12);
            akcje.TabIndex = 1;
            akcje.Controls.Add(dodajPrzycisk);
            akcje.Controls.Add(rozpocznijPrzycisk);
            akcje.Controls.Add(zamknijPrzycisk);

            dodajPrzycisk.AutoSize = true;
            dodajPrzycisk.Margin = new Padding(0, 0, 8, 0);
            dodajPrzycisk.MinimumSize = new Size(0, 33);
            dodajPrzycisk.Padding = new Padding(8, 0, 8, 0);
            dodajPrzycisk.FlatStyle = FlatStyle.Flat;
            dodajPrzycisk.FlatAppearance.BorderColor = Color.FromArgb(32, 83, 153);
            dodajPrzycisk.BackColor = Color.FromArgb(32, 83, 153);
            dodajPrzycisk.ForeColor = Color.White;
            dodajPrzycisk.UseVisualStyleBackColor = false;
            dodajPrzycisk.Name = "dodajPrzycisk";
            dodajPrzycisk.TabIndex = 0;
            dodajPrzycisk.Text = "Nowe zgłoszenie";

            rozpocznijPrzycisk.AutoSize = true;
            rozpocznijPrzycisk.Margin = new Padding(0, 0, 8, 0);
            rozpocznijPrzycisk.MinimumSize = new Size(0, 33);
            rozpocznijPrzycisk.Padding = new Padding(8, 0, 8, 0);
            rozpocznijPrzycisk.FlatStyle = FlatStyle.Flat;
            rozpocznijPrzycisk.FlatAppearance.BorderColor = Color.FromArgb(194, 205, 218);
            rozpocznijPrzycisk.BackColor = Color.FromArgb(242, 245, 249);
            rozpocznijPrzycisk.ForeColor = Color.MidnightBlue;
            rozpocznijPrzycisk.UseVisualStyleBackColor = false;
            rozpocznijPrzycisk.Enabled = false;
            rozpocznijPrzycisk.Name = "rozpocznijPrzycisk";
            rozpocznijPrzycisk.TabIndex = 1;
            rozpocznijPrzycisk.Text = "Rozpocznij naprawę";

            zamknijPrzycisk.AutoSize = true;
            zamknijPrzycisk.Margin = new Padding(0, 0, 8, 0);
            zamknijPrzycisk.MinimumSize = new Size(0, 33);
            zamknijPrzycisk.Padding = new Padding(8, 0, 8, 0);
            zamknijPrzycisk.FlatStyle = FlatStyle.Flat;
            zamknijPrzycisk.FlatAppearance.BorderColor = Color.FromArgb(194, 205, 218);
            zamknijPrzycisk.BackColor = Color.FromArgb(242, 245, 249);
            zamknijPrzycisk.ForeColor = Color.MidnightBlue;
            zamknijPrzycisk.UseVisualStyleBackColor = false;
            zamknijPrzycisk.Enabled = false;
            zamknijPrzycisk.Name = "zamknijPrzycisk";
            zamknijPrzycisk.TabIndex = 2;
            zamknijPrzycisk.Text = "Zamknij zgłoszenie";

            tabela.AccessibleName = "Lista zgłoszeń serwisowych";
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AllowUserToResizeRows = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabela.Columns.AddRange(kolumnaId, kolumnaSprzet, kolumnaNumer, kolumnaOpis, kolumnaZgloszenie, kolumnaZakonczenie, kolumnaStatus);
            tabela.Dock = DockStyle.Fill;
            tabela.EnableHeadersVisualStyles = false;
            tabela.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 238, 246);
            tabela.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(22, 36, 57);
            tabela.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 238, 246);
            tabela.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 36, 57);
            tabela.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tabela.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            tabela.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 234, 253);
            tabela.DefaultCellStyle.SelectionForeColor = Color.FromArgb(22, 36, 57);
            tabela.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
            tabela.GridColor = Color.FromArgb(221, 228, 237);
            tabela.Margin = Padding.Empty;
            tabela.MultiSelect = false;
            tabela.Name = "tabela";
            tabela.ReadOnly = true;
            tabela.RowHeadersVisible = false;
            tabela.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabela.ShowCellToolTips = true;
            tabela.TabIndex = 2;

            kolumnaId.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            kolumnaId.HeaderText = "ID";
            kolumnaId.MinimumWidth = 40;
            kolumnaId.Width = 46;
            kolumnaId.Name = "kolumnaId";
            kolumnaId.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaSprzet.FillWeight = 108F;
            kolumnaSprzet.HeaderText = "Sprzęt";
            kolumnaSprzet.MinimumWidth = 94;
            kolumnaSprzet.Name = "kolumnaSprzet";
            kolumnaSprzet.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaNumer.FillWeight = 91F;
            kolumnaNumer.HeaderText = "Numer seryjny";
            kolumnaNumer.MinimumWidth = 91;
            kolumnaNumer.Name = "kolumnaNumer";
            kolumnaNumer.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaOpis.FillWeight = 285F;
            kolumnaOpis.HeaderText = "Opis usterki";
            kolumnaOpis.MinimumWidth = 125;
            kolumnaOpis.Name = "kolumnaOpis";
            kolumnaOpis.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaZgloszenie.FillWeight = 112F;
            kolumnaZgloszenie.HeaderText = "Data zgłoszenia";
            kolumnaZgloszenie.MinimumWidth = 110;
            kolumnaZgloszenie.Name = "kolumnaZgloszenie";
            kolumnaZgloszenie.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaZakonczenie.FillWeight = 112F;
            kolumnaZakonczenie.HeaderText = "Data zakończenia";
            kolumnaZakonczenie.MinimumWidth = 110;
            kolumnaZakonczenie.Name = "kolumnaZakonczenie";
            kolumnaZakonczenie.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaStatus.FillWeight = 76F;
            kolumnaStatus.HeaderText = "Status";
            kolumnaStatus.MinimumWidth = 86;
            kolumnaStatus.Name = "kolumnaStatus";
            kolumnaStatus.SortMode = DataGridViewColumnSortMode.NotSortable;

            licznik.AutoSize = true;
            licznik.ForeColor = Color.FromArgb(69, 84, 105);
            licznik.Margin = new Padding(0, 10, 0, 0);
            licznik.Name = "licznik";
            licznik.Text = "Wyświetlono: 0";
            bladListy.AutoSize = true;
            bladListy.ForeColor = Color.FromArgb(158, 36, 44);
            bladListy.Margin = new Padding(0, 4, 0, 0);
            bladListy.Visible = false;
            bladListy.Name = "bladListy";

            AccessibleName = "Zgłoszenia serwisowe";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(uklad);
            Name = "ZgloszeniaView";
            Padding = new Padding(30, 26, 30, 26);
            Size = new Size(800, 620);
            TabStop = false;
            akcje.ResumeLayout(false);
            akcje.PerformLayout();
            filtry.ResumeLayout(false);
            filtry.PerformLayout();
            karta.ResumeLayout(false);
            karta.PerformLayout();
            uklad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)tabela).EndInit();
            ResumeLayout(false);
        }
    }
}
