using System.Globalization;

namespace PropertyManagerFL.Application.Formatting;

/// <summary>
/// Formata valores monetários das cartas e contratos. Os valores são sempre em
/// euros — a moeda não muda com o idioma do documento. A cultura define apenas
/// os separadores, a ordem dos símbolos e as casas decimais.
/// </summary>
public static class EuroAmount
{
    private const string EuroSymbol = "€";

    /// <summary>
    /// Formata o valor com o símbolo do euro na cultura indicada. Em inglês (US)
    /// produz <c>€650.00</c> em vez do <c>$650.00</c> da cultura nativa.
    /// </summary>
    public static string Format(decimal value, CultureInfo? culture)
    {
        var format = (NumberFormatInfo)(culture ?? DocumentCulture.GetCultureInfo(null)).NumberFormat.Clone();
        format.CurrencySymbol = EuroSymbol;
        format.CurrencyDecimalDigits = 2;

        return value.ToString("C2", format);
    }

    /// <summary>
    /// Overload para os pontos onde só existe o nome da cultura.
    /// </summary>
    public static string Format(decimal value, string? cultureName)
        => Format(value, DocumentCulture.GetCultureInfo(cultureName));
}
