using System.Globalization;

namespace ITAssetManager.Forms
{
    public sealed class PolePamieciRam : NumericUpDown
    {
        public PolePamieciRam()
        {
            UserEdit = false;
        }

        internal bool SprobujOdczytac(out int ramGB)
        {
            return int.TryParse(Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out ramGB) && ramGB > 0;
        }

        protected override void ValidateEditText()
        {
            if (SprobujOdczytac(out _))
                base.ValidateEditText();
        }

        protected override void UpdateEditText()
        {
            if (!UserEdit || SprobujOdczytac(out _))
                base.UpdateEditText();
        }

        protected override void OnTextBoxKeyPress(object? source, KeyPressEventArgs argumenty)
        {
            // Zachowaj wpisany separator do sprawdzenia przy zapisie
            OnKeyPress(argumenty);
        }

        public override void UpButton()
        {
            if (SprobujOdczytac(out _))
                base.UpButton();
        }

        public override void DownButton()
        {
            if (SprobujOdczytac(out _))
                base.DownButton();
        }
    }
}
