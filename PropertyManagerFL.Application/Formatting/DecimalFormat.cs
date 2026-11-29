using System.Globalization;

namespace PropertyManagerFL.Application.Formatting
{
    /// <summary>
    /// Conversão de decimais recebidos como texto (ex.: parâmetros na URL) independente da cultura do servidor.
    /// Aceita tanto "1234.56" como "1234,56"; nunca aplica separador de milhares.
    /// </summary>
    public static class DecimalFormat
    {
        public static bool TryParseDecimal(string? value, out decimal result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var normalized = value.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out result);
        }

        public static string ToInvariantString(decimal value) =>
            value.ToString(CultureInfo.InvariantCulture);
    }
}
