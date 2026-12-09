namespace ITAssetManager.Forms
{
    partial class PracownikDialog
    {
        private TableLayoutPanel formularz;
        private Label naglowek;
        private Label imieEtykieta;
        private TextBox imiePole;
        private Label nazwiskoEtykieta;
        private TextBox nazwiskoPole;
        private Label dzialEtykieta;
        private TextBox dzialPole;
        private Label komunikat;
        private FlowLayoutPanel akcje;
        private Button zapiszPrzycisk;
        private Button anulujPrzycisk;

        private void InitializeComponent()
        {
            formularz = new TableLayoutPanel();
            naglowek = new Label();
            imieEtykieta = new Label();
            imiePole = new TextBox();
            nazwiskoEtykieta = new Label();
            nazwiskoPole = new TextBox();
            dzialEtykieta = new Label();
            dzialPole = new TextBox();
            komunikat = new Label();
            akcje = new FlowLayoutPanel();
            zapiszPrzycisk = new Button();
            anulujPrzycisk = new Button();
            formularz.SuspendLayout();
            akcje.SuspendLayout();
            SuspendLayout();

            formularz.ColumnCount = 2;
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            formularz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            formularz.RowCount = 6;
            formularz.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            formularz.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formularz.Dock = DockStyle.Fill;
            formularz.Padding = new Padding(22);
            formularz.Controls.Add(naglowek, 0, 0);
            formularz.SetColumnSpan(naglowek, 2);
            formularz.Controls.Add(imieEtykieta, 0, 1);
            formularz.Controls.Add(imiePole, 1, 1);
            formularz.Controls.Add(nazwiskoEtykieta, 0, 2);
            formularz.Controls.Add(nazwiskoPole, 1, 2);
            formularz.Controls.Add(dzialEtykieta, 0, 3);
            formularz.Controls.Add(dzialPole, 1, 3);
            formularz.Controls.Add(komunikat, 0, 4);
            formularz.SetColumnSpan(komunikat, 2);
            formularz.Controls.Add(akcje, 0, 5);
            formularz.SetColumnSpan(akcje, 2);

            naglowek.Dock = DockStyle.Fill;
            naglowek.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            naglowek.ForeColor = Color.FromArgb(22, 36, 57);
            naglowek.Margin = Padding.Empty;
            naglowek.Text = "Dodaj pracownika";

            imieEtykieta.AutoSize = true;
            imieEtykieta.Dock = DockStyle.Fill;
            imieEtykieta.Margin = new Padding(0, 0, 10, 8);
            imieEtykieta.Text = "Imię";
            imieEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            imiePole.AccessibleName = "Imię";
            imiePole.Dock = DockStyle.Top;
            imiePole.Margin = new Padding(0, 0, 0, 8);
            imiePole.Name = "imiePole";
            imiePole.TabIndex = 0;

            nazwiskoEtykieta.AutoSize = true;
            nazwiskoEtykieta.Dock = DockStyle.Fill;
            nazwiskoEtykieta.Margin = new Padding(0, 0, 10, 8);
            nazwiskoEtykieta.Text = "Nazwisko";
            nazwiskoEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            nazwiskoPole.AccessibleName = "Nazwisko";
            nazwiskoPole.Dock = DockStyle.Top;
            nazwiskoPole.Margin = new Padding(0, 0, 0, 8);
            nazwiskoPole.Name = "nazwiskoPole";
            nazwiskoPole.TabIndex = 1;

            dzialEtykieta.AutoSize = true;
            dzialEtykieta.Dock = DockStyle.Fill;
            dzialEtykieta.Margin = new Padding(0, 0, 10, 8);
            dzialEtykieta.Text = "Dział";
            dzialEtykieta.TextAlign = ContentAlignment.MiddleLeft;
            dzialPole.AccessibleName = "Dział";
            dzialPole.Dock = DockStyle.Top;
            dzialPole.Margin = new Padding(0, 0, 0, 8);
            dzialPole.Name = "dzialPole";
            dzialPole.TabIndex = 2;

            komunikat.AccessibleName = "Komunikat o błędzie";
            komunikat.Dock = DockStyle.Fill;
            komunikat.ForeColor = Color.FromArgb(158, 36, 44);
            komunikat.Margin = new Padding(0, 4, 0, 6);
            komunikat.Name = "komunikat";
            akcje.AutoSize = true;
            akcje.Dock = DockStyle.Fill;
            akcje.FlowDirection = FlowDirection.RightToLeft;
            akcje.Margin = Padding.Empty;
            akcje.TabIndex = 3;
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
            ClientSize = new Size(470, 290);
            Controls.Add(formularz);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PracownikDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Dodaj pracownika";
            akcje.ResumeLayout(false);
            akcje.PerformLayout();
            formularz.ResumeLayout(false);
            formularz.PerformLayout();
            ResumeLayout(false);
        }
    }
}
