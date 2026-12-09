namespace ITAssetManager.Forms
{
    partial class MainForm
    {
        /// <summary>
        ///  Kontener składników formularza.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Zwalnia zasoby używane przez formularz.
        /// </summary>
        /// <param name="disposing">Wartość true oznacza zwolnienie zasobów zarządzanych.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez projektant Windows Forms

        /// <summary>
        ///  Metoda wymagana przez projektant formularzy.
        ///  Zawartość tej metody jest zarządzana przez projektant.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Text = "IT Asset Manager";
        }

        #endregion
    }
}
