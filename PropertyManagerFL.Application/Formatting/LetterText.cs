using System.Globalization;
using PropertyManagerFLApplication.Utilities;

namespace PropertyManagerFL.Application.Formatting;

/// <summary>
/// Texto de cartas que depende da língua do documento, como a lista de meses
/// em atraso ("Março e Abril de 2026" / "Marzo y Abril de 2026" /
/// "Mars et Avril 2026" / "March and April 2026").
/// </summary>
public static class LetterText
{
    /// <summary>
    /// Constrói a lista de meses em atraso para a carta de rendas. A partir do
    /// primeiro mês em falta, junta <paramref name="monthsDue"/> meses com a
    /// conjunção da língua e acrescenta o ano no formato dessa língua.
    /// </summary>
    public static string FormatDueMonths(DateTime firstMonth, int monthsDue, CultureInfo culture)
    {
        ArgumentNullException.ThrowIfNull(culture);

        var count = monthsDue > 0 ? monthsDue : 1;
        var months = Enumerable.Range(0, count)
            .Select(offset => firstMonth.AddMonths(offset).ToString("MMMM", culture).ToTitleCase(culture))
            .ToList();

        var conjunction = culture.TwoLetterISOLanguageName switch
        {
            "es" => " y",
            "fr" => " et",
            "en" => " and",
            _ => " e"
        };

        var dueMonths = months.Count == 1
            ? months[0]
            : string.Join(", ", months.Take(months.Count - 1)) + conjunction + " " + months[^1];

        var yearSeparator = culture.TwoLetterISOLanguageName is "pt" or "es" ? " de " : " ";
        return dueMonths + yearSeparator + firstMonth.ToString("yyyy", CultureInfo.InvariantCulture);
    }
}
