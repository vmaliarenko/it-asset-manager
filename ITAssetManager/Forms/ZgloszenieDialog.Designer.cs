namespace ITAssetManager.Forms
{
    partial class ZgloszenieDialog
    {
        private TableLayoutPanel formularz;
        private Label naglowek;
        private Label sprzetEtykieta;
        private ComboBox sprzetPole;
        private Label opisEtykieta;
        private TextBox opisPole;
        private Label komunikat;
        private FlowLayoutPanel akcje;
        private Button zapiszPrzycisk;
        private Button anulujPrzycisk;

        private void InitializeComponent()
        {
            formularz = new TableLayoutPanel();
            naglowek = new Label();
            sprzetEtykieta = new Label();
            sprzetPole = new ComboBox();
            opisEtykieta = new Label();
            opisPole = new TextBox();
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
            formularz.Controls.Add(opisEtykieta, 0, 2);
            formularz.Controls.Add(opisPole, 1, 2);
            formularz.Controls.Add(komunikat, 0, 3);
            formularz.SetColumnSpan(komunikat, 2);
            formularz.Controls.Add(akcje, 0, 4);
            formularz.SetColumnSpan(akcje, 2);

            naglowek.Dock = DockStyle.Fill;
            naglowek.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            naglowek.ForeColor = Color.FromArgb(22, 36, 57);
            naglowek.Margin = Padding.Empty;
            naglowek.Text = "Nowe zgłoszenie";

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

            opisEtykieta.AutoSize = true;
            opisEtykieta.Dock = DockStyle.Fill;
            opisEtykieta.Margin = new Padding(0, 0, 10, 8);
            opisEtykieta.Text = "Opis usterki";
            opisEtykieta.TextAlign = ContentAlignment.TopLeft;
            opisPole.AccessibleName = "Opis usterki";
            opisPole.Dock = DockStyle.Top;
            opisPole.Multiline = true;
            opisPole.ScrollBars = ScrollBars.Vertical;
            opisPole.Height = 105;
            opisPole.Margin = new Padding(0, 0, 0, 8);
            opisPole.Name = "opisPole";
            opisPole.TabIndex = 1;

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
            ClientSize = new Size(590, 330);
            Controls.Add(formularz);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ZgloszenieDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nowe zgłoszenie";
            akcje.ResumeLayout(false);
            akcje.PerformLayout();
            formularz.ResumeLayout(false);
            formularz.PerformLayout();
            ResumeLayout(false);
        }
    }
}
