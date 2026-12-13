namespace ITAssetManager.Forms
{
    partial class SprzetDialog
    {
        private TableLayoutPanel formularz;
        private Label naglowek;
        private Label typEtykieta;
        private ComboBox typPole;
        private Label nazwaEtykieta;
        private TextBox nazwaPole;
        private Label numerEtykieta;
        private TextBox numerPole;
        private Label procesorEtykieta;
        private TextBox procesorPole;
        private Label ramEtykieta;
        private PolePamieciRam ramPole;
        private Label przekatnaEtykieta;
        private TextBox przekatnaPole;
        private Label rodzajEtykieta;
        private TextBox rodzajPole;
        private Label komunikat;
        private FlowLayoutPanel akcje;
        private Button zapiszPrzycisk;
        private Button anulujPrzycisk;

        private void InitializeComponent()
        {
            formularz = new TableLayoutPanel();
            naglowek = new Label();
            typEtykieta = new Label();
            typPole = new ComboBox();
            nazwaEtykieta = new Label();
            nazwaPole = new TextBox();
            numerEtykieta = new Label();
            numerPole = new TextBox();
            procesorEtykieta = new Label();
            procesorPole = new TextBox();
            ramEtykieta = new Label();
            ramPole = new PolePamieciRam();
            przekatnaEtykieta = new Label();
            przekatnaPole = new TextBox();
            rodzajEtykieta = new Label();
            rodzajPole = new TextBox();
            komunikat = new Label();
            akcje = new FlowLayoutPanel();
            zapiszPrzycisk = new Button();
            anulujPrzycisk = new Button();
            ((System.ComponentModel.ISupportInitialize)ramPole).BeginInit();
            formularz.SuspendLayout();
            akcje.SuspendLayout();
            SuspendLayout();

            formularz.ColumnCount = 2;
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 178F));
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formularz.RowCount = 10;
            formularz.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.Dock = DockStyle.Fill;
            formularz.Padding = new Padding(22);
            formularz.Controls.Add(naglowek, 0, 0);
            formularz.SetColumnSpan(naglowek, 2);
            formularz.Controls.Add(typEtykieta, 0, 1);
            formularz.Controls.Add(typPole, 1, 1);
            formularz.Controls.Add(nazwaEtykieta, 0, 2);
            formularz.Controls.Add(nazwaPole, 1, 2);
            formularz.Controls.Add(numerEtykieta, 0, 3);
            formularz.Controls.Add(numerPole, 1, 3);
            formularz.Controls.Add(procesorEtykieta, 0, 4);
            formularz.Controls.Add(procesorPole, 1, 4);
            formularz.Controls.Add(ramEtykieta, 0, 5);
            formularz.Controls.Add(ramPole, 1, 5);
            formularz.Controls.Add(przekatnaEtykieta, 0, 6);
            formularz.Controls.Add(przekatnaPole, 1, 6);
            formularz.Controls.Add(rodzajEtykieta, 0, 7);
            formularz.Controls.Add(rodzajPole, 1, 7);
            formularz.Controls.Add(komunikat, 0, 8);
            formularz.SetColumnSpan(komunikat, 2);
            formularz.Controls.Add(akcje, 0, 9);
            formularz.SetColumnSpan(akcje, 2);

            naglowek.Dock = DockStyle.Fill;
            naglowek.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            naglowek.ForeColor = Color.FromArgb(22, 36, 57);
            naglowek.Margin = Padding.Empty;
            naglowek.Text = "Dodaj sprzęt";

            typEtykieta.AutoSize = true;
            typEtykieta.Dock = DockStyle.Fill;
            typEtykieta.Margin = new Padding(0, 0, 10, 8);
            typEtykieta.Text = "Typ sprzętu";
            typEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            typPole.AccessibleName = "Typ sprzętu";
            typPole.Dock = DockStyle.Top;
            typPole.Margin = new Padding(0, 0, 0, 8);
            typPole.Name = "typPole";
            typPole.TabIndex = 0;

            nazwaEtykieta.AutoSize = true;
            nazwaEtykieta.Dock = DockStyle.Fill;
            nazwaEtykieta.Margin = new Padding(0, 0, 10, 8);
            nazwaEtykieta.Text = "Nazwa";
            nazwaEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            nazwaPole.AccessibleName = "Nazwa";
            nazwaPole.Dock = DockStyle.Top;
            nazwaPole.Margin = new Padding(0, 0, 0, 8);
            nazwaPole.Name = "nazwaPole";
            nazwaPole.TabIndex = 1;

            numerEtykieta.AutoSize = true;
            numerEtykieta.Dock = DockStyle.Fill;
            numerEtykieta.Margin = new Padding(0, 0, 10, 8);
            numerEtykieta.Text = "Numer seryjny";
            numerEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            numerPole.AccessibleName = "Numer seryjny";
            numerPole.Dock = DockStyle.Top;
            numerPole.Margin = new Padding(0, 0, 0, 8);
            numerPole.Name = "numerPole";
            numerPole.TabIndex = 2;

            procesorEtykieta.AutoSize = true;
            procesorEtykieta.Dock = DockStyle.Fill;
            procesorEtykieta.Margin = new Padding(0, 0, 10, 8);
            procesorEtykieta.Text = "Procesor";
            procesorEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            procesorPole.AccessibleName = "Procesor";
            procesorPole.Dock = DockStyle.Top;
            procesorPole.Margin = new Padding(0, 0, 0, 8);
            procesorPole.Name = "procesorPole";
            procesorPole.TabIndex = 3;

            ramEtykieta.AutoSize = true;
            ramEtykieta.Dock = DockStyle.Fill;
            ramEtykieta.Margin = new Padding(0, 0, 10, 8);
            ramEtykieta.Text = "Pamięć RAM (GB)";
            ramEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            ramPole.AccessibleName = "Pamięć RAM (GB)";
            ramPole.Dock = DockStyle.Top;
            ramPole.Margin = new Padding(0, 0, 0, 8);
            ramPole.Name = "ramPole";
            ramPole.TabIndex = 4;

            przekatnaEtykieta.AutoSize = true;
            przekatnaEtykieta.Dock = DockStyle.Fill;
            przekatnaEtykieta.Margin = new Padding(0, 0, 10, 8);
            przekatnaEtykieta.Text = "Przekątna ekranu (cale)";
            przekatnaEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            przekatnaPole.AccessibleName = "Przekątna ekranu (cale)";
            przekatnaPole.Dock = DockStyle.Top;
            przekatnaPole.Margin = new Padding(0, 0, 0, 8);
            przekatnaPole.Name = "przekatnaPole";
            przekatnaPole.TabIndex = 5;

            rodzajEtykieta.AutoSize = true;
            rodzajEtykieta.Dock = DockStyle.Fill;
            rodzajEtykieta.Margin = new Padding(0, 0, 10, 8);
            rodzajEtykieta.Text = "Rodzaj akcesorium";
            rodzajEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            rodzajPole.AccessibleName = "Rodzaj akcesorium";
            rodzajPole.Dock = DockStyle.Top;
            rodzajPole.Margin = new Padding(0, 0, 0, 8);
            rodzajPole.Name = "rodzajPole";
            rodzajPole.TabIndex = 6;

            typPole.DropDownStyle = ComboBoxStyle.DropDownList;
            ramPole.Maximum = int.MaxValue;
            ramPole.Minimum = 1;
            ramPole.Value = 8;

            komunikat.AccessibleName = "Komunikat o błędzie";
            komunikat.Dock = DockStyle.Fill;
            komunikat.ForeColor = Color.FromArgb(158, 36, 44);
            komunikat.Margin = new Padding(0, 4, 0, 6);
            komunikat.Name = "komunikat";
            akcje.AutoSize = true;
            akcje.Dock = DockStyle.Fill;
            akcje.FlowDirection = FlowDirection.RightToLeft;
            akcje.Margin = Padding.Empty;
            akcje.TabIndex = 7;
            akcje.Controls.Add(zapiszPrzycisk);
            akcje.Controls.Add(anulujPrzycisk);

            zapiszPrzycisk.AutoSize = true;
            zapiszPrzycisk.BackColor = Color.FromArgb(32, 83, 153);
            zapiszPrzycisk.FlatStyle = FlatStyle.Flat;
            zapiszPrzycisk.FlatAppearance.BorderSize = 0;
            zapiszPrzycisk.ForeColor = Color.White;
            zapiszPrzycisk.Margin = Padding.Empty;
            zapiszPrzycisk.MinimumSize = new Size(96, 34);
            zapiszPrzycisk.Name = "zapiszPrzycisk";
            zapiszPrzycisk.TabIndex = 0;
            zapiszPrzycisk.Text = "Zapisz";
            zapiszPrzycisk.UseVisualStyleBackColor = false;

            anulujPrzycisk.AutoSize = true;
            anulujPrzycisk.CausesValidation = false;
            anulujPrzycisk.DialogResult = DialogResult.Cancel;
            anulujPrzycisk.Margin = new Padding(0, 0, 8, 0);
            anulujPrzycisk.MinimumSize = new Size(96, 34);
            anulujPrzycisk.Name = "anulujPrzycisk";
            anulujPrzycisk.TabIndex = 1;
            anulujPrzycisk.Text = "Anuluj";

            AcceptButton = zapiszPrzycisk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = anulujPrzycisk;
            ClientSize = new Size(510, 365);
            Controls.Add(formularz);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SprzetDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj sprzęt";
            akcje.ResumeLayout(false);
            akcje.PerformLayout();
            formularz.ResumeLayout(false);
            formularz.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ramPole).EndInit();
            ResumeLayout(false);
        }
    }
}
