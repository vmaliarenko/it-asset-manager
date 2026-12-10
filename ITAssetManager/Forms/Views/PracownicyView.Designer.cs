namespace ITAssetManager.Forms.Views
{
    partial class PracownicyView
    {
        private TableLayoutPanel uklad;
        private TableLayoutPanel karta;
        private TableLayoutPanel filtry;
        private FlowLayoutPanel akcje;
        private Label naglowek;
        private Label etykietaSzukania;
        private Label etykietaDzialu;
        private TextBox szukajPole;
        private ComboBox dzialFiltr;
        private Button dodajPrzycisk;
        private Button edytujPrzycisk;
        private Button usunPrzycisk;
        private DataGridView tabela;
        private DataGridViewTextBoxColumn kolumnaId;
        private DataGridViewTextBoxColumn kolumnaImie;
        private DataGridViewTextBoxColumn kolumnaNazwisko;
        private DataGridViewTextBoxColumn kolumnaDzial;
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
            etykietaDzialu = new Label();
            szukajPole = new TextBox();
            dzialFiltr = new ComboBox();
            dodajPrzycisk = new Button();
            edytujPrzycisk = new Button();
            usunPrzycisk = new Button();
            tabela = new DataGridView();
            kolumnaId = new DataGridViewTextBoxColumn();
            kolumnaImie = new DataGridViewTextBoxColumn();
            kolumnaNazwisko = new DataGridViewTextBoxColumn();
            kolumnaDzial = new DataGridViewTextBoxColumn();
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
            naglowek.Text = "Pracownicy";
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
            filtry.Controls.Add(etykietaDzialu, 1, 0);
            filtry.Controls.Add(szukajPole, 0, 1);
            filtry.Controls.Add(dzialFiltr, 1, 1);

            etykietaSzukania.AutoSize = true;
            etykietaSzukania.Margin = new Padding(0, 0, 0, 4);
            etykietaSzukania.Text = "Imię lub nazwisko";
            etykietaDzialu.AutoSize = true;
            etykietaDzialu.Margin = new Padding(0, 0, 0, 4);
            etykietaDzialu.Text = "Dział";

            szukajPole.AccessibleName = "Szukaj według imienia lub nazwiska";
            szukajPole.Dock = DockStyle.Top;
            szukajPole.Margin = new Padding(0, 0, 12, 0);
            szukajPole.Name = "szukajPole";
            szukajPole.TabIndex = 0;
            dzialFiltr.AccessibleName = "Filtruj według działu";
            dzialFiltr.Dock = DockStyle.Top;
            dzialFiltr.DropDownStyle = ComboBoxStyle.DropDownList;
            dzialFiltr.Margin = Padding.Empty;
            dzialFiltr.Name = "dzialFiltr";
            dzialFiltr.TabIndex = 1;

            akcje.AutoSize = true;
            akcje.Dock = DockStyle.Top;
            akcje.Margin = new Padding(0, 0, 0, 12);
            akcje.TabIndex = 1;
            akcje.Controls.Add(dodajPrzycisk);
            akcje.Controls.Add(edytujPrzycisk);
            akcje.Controls.Add(usunPrzycisk);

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
            dodajPrzycisk.Text = "Dodaj pracownika";

            edytujPrzycisk.AutoSize = true;
            edytujPrzycisk.Margin = new Padding(0, 0, 8, 0);
            edytujPrzycisk.MinimumSize = new Size(0, 33);
            edytujPrzycisk.Padding = new Padding(8, 0, 8, 0);
            edytujPrzycisk.FlatStyle = FlatStyle.Flat;
            edytujPrzycisk.FlatAppearance.BorderColor = Color.FromArgb(194, 205, 218);
            edytujPrzycisk.BackColor = Color.FromArgb(242, 245, 249);
            edytujPrzycisk.ForeColor = Color.MidnightBlue;
            edytujPrzycisk.UseVisualStyleBackColor = false;
            edytujPrzycisk.Enabled = false;
            edytujPrzycisk.Name = "edytujPrzycisk";
            edytujPrzycisk.TabIndex = 1;
            edytujPrzycisk.Text = "Edytuj";

            usunPrzycisk.AutoSize = true;
            usunPrzycisk.Margin = new Padding(0, 0, 8, 0);
            usunPrzycisk.MinimumSize = new Size(0, 33);
            usunPrzycisk.Padding = new Padding(8, 0, 8, 0);
            usunPrzycisk.FlatStyle = FlatStyle.Flat;
            usunPrzycisk.FlatAppearance.BorderColor = Color.FromArgb(194, 205, 218);
            usunPrzycisk.BackColor = Color.FromArgb(242, 245, 249);
            usunPrzycisk.ForeColor = Color.MidnightBlue;
            usunPrzycisk.UseVisualStyleBackColor = false;
            usunPrzycisk.Enabled = false;
            usunPrzycisk.Name = "usunPrzycisk";
            usunPrzycisk.TabIndex = 2;
            usunPrzycisk.Text = "Usuń";

            tabela.AccessibleName = "Lista pracowników";
            tabela.AllowUserToAddRows = false;
            tabela.AllowUserToDeleteRows = false;
            tabela.AllowUserToResizeRows = false;
            tabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabela.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            tabela.BackgroundColor = Color.White;
            tabela.BorderStyle = BorderStyle.None;
            tabela.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabela.Columns.AddRange(kolumnaId, kolumnaImie, kolumnaNazwisko, kolumnaDzial);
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

            kolumnaImie.FillWeight = 90F;
            kolumnaImie.HeaderText = "Imię";
            kolumnaImie.MinimumWidth = 82;
            kolumnaImie.Name = "kolumnaImie";
            kolumnaImie.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaNazwisko.FillWeight = 125F;
            kolumnaNazwisko.HeaderText = "Nazwisko";
            kolumnaNazwisko.MinimumWidth = 100;
            kolumnaNazwisko.Name = "kolumnaNazwisko";
            kolumnaNazwisko.SortMode = DataGridViewColumnSortMode.NotSortable;

            kolumnaDzial.FillWeight = 105F;
            kolumnaDzial.HeaderText = "Dział";
            kolumnaDzial.MinimumWidth = 86;
            kolumnaDzial.Name = "kolumnaDzial";
            kolumnaDzial.SortMode = DataGridViewColumnSortMode.NotSortable;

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

            AccessibleName = "Pracownicy";
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(uklad);
            Name = "PracownicyView";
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
