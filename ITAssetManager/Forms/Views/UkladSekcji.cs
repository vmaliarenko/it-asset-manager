namespace ITAssetManager.Forms.Views
{
    internal static class UkladSekcji
    {
        internal static void Przygotuj(UserControl widok, string tytul, string opis)
        {
            widok.SuspendLayout();
            widok.AutoScaleDimensions = new SizeF(96F, 96F);
            widok.AutoScaleMode = AutoScaleMode.Dpi;
            widok.AccessibleName = tytul;
            widok.Padding = new Padding(30, 26, 30, 26);
            widok.TabStop = false;

            var uklad = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 3,
                Dock = DockStyle.Fill,
                Margin = Padding.Empty
            };
            uklad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            uklad.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
            uklad.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var naglowek = new Label
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 14),
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 36, 57),
                Text = tytul,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = Padding.Empty,
                Padding = new Padding(22, 14, 22, 14),
                BackColor = Color.White
            };
            var komunikat = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(69, 84, 105),
                Text = opis,
                TextAlign = ContentAlignment.MiddleLeft
            };

            panel.Controls.Add(komunikat);
            uklad.Controls.Add(naglowek, 0, 0);
            uklad.Controls.Add(panel, 0, 1);
            widok.Controls.Add(uklad);
            widok.ResumeLayout();
        }
    }
}
