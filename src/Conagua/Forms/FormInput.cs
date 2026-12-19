using System.Globalization;
using System.Windows.Forms;

namespace Conagua.Forms
{
    internal static class FormInput
    {
        public static void SoloNumeros(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static void SoloDecimales(KeyPressEventArgs e, TextBox textBox)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
            {
                return;
            }
            char separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
            bool isSeparator = e.KeyChar == separator || e.KeyChar == '.';
            if (isSeparator && !textBox.Text.Contains(separator) && !textBox.Text.Contains('.'))
            {
                return;
            }
            e.Handled = true;
        }

        public static bool TryParseDecimal(string text, out decimal value)
        {
            string clean = (text ?? string.Empty).Trim();
            if (clean.Length == 0)
            {
                value = 0m;
                return false;
            }
            if (decimal.TryParse(clean, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                return true;
            }
            string normalized = clean.Replace(',', '.');
            return decimal.TryParse(
                normalized,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out value);
        }

        public static bool TryParseEntero(string text, out int value)
        {
            return int.TryParse((text ?? string.Empty).Trim(), out value);
        }
    }
}
