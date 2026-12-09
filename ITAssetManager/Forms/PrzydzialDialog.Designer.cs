namespace ITAssetManager.Forms
{
    partial class PrzydzialDialog
    {
        private TableLayoutPanel formularz;
        private Label naglowek;
        private Label sprzetEtykieta;
        private ComboBox sprzetPole;
        private Label pracownikEtykieta;
        private ComboBox pracownikPole;
        private Label komunikat;
        private FlowLayoutPanel akcje;
        private Button przydzielPrzycisk;
        private Button anulujPrzycisk;

        private void InitializeComponent()
        {
            formularz = new TableLayoutPanel();
            naglowek = new Label();
            sprzetEtykieta = new Label();
            sprzetPole = new ComboBox();
            pracownikEtykieta = new Label();
            pracownikPole = new ComboBox();
            komunikat = new Label();
            akcje = new FlowLayoutPanel();
            przydzielPrzycisk = new Button();
            anulujPrzycisk = new Button();
            formularz.SuspendLayout();
            akcje.SuspendLayout();
            SuspendLayout();

            formularz.ColumnCount = 2;
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formularz.RowCount = 5;
            formularz.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.Dock = DockStyle.Fill;
            formularz.Padding = new Padding(22);
            formularz.Controls.Add(naglowek, 0, 0);
            formularz.SetColumnSpan(naglowek, 2);
            formularz.Controls.Add(sprzetEtykieta, 0, 1);
            formularz.Controls.Add(sprzetPole, 1, 1);
            formularz.Controls.Add(pracownikEtykieta, 0, 2);
            formularz.Controls.Add(pracownikPole, 1, 2);
            formularz.Controls.Add(komunikat, 0, 3);
            formularz.SetColumnSpan(komunikat, 2);
            formularz.Controls.Add(akcje, 0, 4);
            formularz.SetColumnSpan(akcje, 2);

            naglowek.Dock = DockStyle.Fill;
            naglowek.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            naglowek.ForeColor = Color.FromArgb(22, 36, 57);
            naglowek.Margin = Padding.Empty;
            naglowek.Text = "Przydziel sprzęt";

            sprzetEtykieta.AutoSize = true;
            sprzetEtykieta.Dock = DockStyle.Fill;
            sprzetEtykieta.Margin = new Padding(0, 0, 10, 8);
            sprzetEtykieta.Text = "Sprzęt";
            sprzetEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            sprzetPole.AccessibleName = "Sprzęt";
            sprzetPole.Dock = DockStyle.Top;
            sprzetPole.DropDownStyle = ComboBoxStyle.DropDownList;
            sprzetPole.Margin = new Padding(0, 0, 0, 8);
            sprzetPole.Name = "sprzetPole";
            sprzetPole.TabIndex = 0;

            pracownikEtykieta.AutoSize = true;
            pracownikEtykieta.Dock = DockStyle.Fill;
            pracownikEtykieta.Margin = new Padding(0, 0, 10, 8);
            pracownikEtykieta.Text = "Pracownik";
            pracownikEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            pracownikPole.AccessibleName = "Pracownik";
            pracownikPole.Dock = DockStyle.Top;
            pracownikPole.DropDownStyle = ComboBoxStyle.DropDownList;
            pracownikPole.Margin = new Padding(0, 0, 0, 8);
            pracownikPole.Name = "pracownikPole";
            pracownikPole.TabIndex = 1;

            komunikat.AccessibleName = "Komunikat o błędzie";
            komunikat.Dock = DockStyle.Fill;
            komunikat.ForeColor = Color.FromArgb(158, 36, 44);
            komunikat.Margin = new Padding(0, 4, 0, 6);
            komunikat.Name = "komunikat";
            akcje.AutoSize = true;
            akcje.Dock = DockStyle.Fill;
            akcje.FlowDirection = FlowDirection.RightToLeft;
            akcje.Margin = Padding.Empty;
            akcje.TabIndex = 2;
            akcje.Controls.Add(przydzielPrzycisk);
            akcje.Controls.Add(anulujPrzycisk);

            przydzielPrzycisk.AutoSize = true;
            przydzielPrzycisk.BackColor = Color.FromArgb(32, 83, 153);
            przydzielPrzycisk.FlatStyle = FlatStyle.Flat;
            przydzielPrzycisk.FlatAppearance.BorderSize = 0;
            przydzielPrzycisk.ForeColor = Color.White;
            przydzielPrzycisk.Margin = Padding.Empty;
            przydzielPrzycisk.MinimumSize = new Size(96, 34);
            przydzielPrzycisk.Name = "przydzielPrzycisk";
            przydzielPrzycisk.TabIndex = 0;
            przydzielPrzycisk.Text = "Przydziel";
            przydzielPrzycisk.UseVisualStyleBackColor = false;

            anulujPrzycisk.AutoSize = true;
            anulujPrzycisk.CausesValidation = false;
            anulujPrzycisk.DialogResult = DialogResult.Cancel;
            anulujPrzycisk.Margin = new Padding(0, 0, 8, 0);
            anulujPrzycisk.MinimumSize = new Size(96, 34);
            anulujPrzycisk.Name = "anulujPrzycisk";
            anulujPrzycisk.TabIndex = 1;
            anulujPrzycisk.Text = "Anuluj";

            AcceptButton = przydzielPrzycisk;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = anulujPrzycisk;
            ClientSize = new Size(590, 275);
            Controls.Add(formularz);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PrzydzialDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Przydziel sprzęt";
            akcje.ResumeLayout(false);
            akcje.PerformLayout();
            formularz.ResumeLayout(false);
            formularz.PerformLayout();
            ResumeLayout(false);
        }
    }
}
