using System.Globalization;

namespace PropertyManagerFL.Application.ViewModels.Contabilidade;

/// <summary>
/// Format/value rules shared by the accounting export UI and the server-side validator.
/// </summary>
public static class ContabilidadeExportRules
{
    public const string CodificacaoUtf8 = "utf-8";
    public const string CodificacaoUtf8NoBom = "utf-8-nobom";

    public static bool IsValidFormato(string? formato) =>
        !string.IsNullOrWhiteSpace(formato) &&
        formato.Trim().ToUpperInvariant() is ContabilidadeExportFormatos.Csv or ContabilidadeExportFormatos.Xlsx;

    public static bool IsValidSeparador(string? separador)
    {
        if (string.IsNullOrEmpty(separador) || separador.Length != 1)
            return false;
        var c = separador[0];
        return c is not ('"' or '\r' or '\n') && c != ' ';
    }

    public static bool IsValidDecimalSeparador(string? decimalSeparador) =>
        decimalSeparador is "." or ",";

    public static bool IsValidCodificacao(string? codificacao) =>
        !string.IsNullOrWhiteSpace(codificacao) &&
        codificacao.Trim().ToLowerInvariant() is CodificacaoUtf8 or CodificacaoUtf8NoBom;

    /// <summary>
    /// A date format is valid only if it round-trips a reference date (day, month and year must
    /// survive formatting/parsing); literal strings such as "abc" or incomplete formats such as
    /// "yyyy" are rejected.
    /// </summary>
    public static bool IsValidFormatoData(string? formatoData)
    {
        if (string.IsNullOrWhiteSpace(formatoData) || formatoData.Trim().Length > 20)
            return false;

        var format = formatoData.Trim();
        // Day, month and year specifiers are all mandatory; literals such as "abc" or partial
        // formats such as "dd/MM" or "yyyy" must be rejected even if the parser accepts them.
        if (!format.Contains('d') || !format.Contains('M') || !format.Contains('y'))
            return false;
        try
        {
            // The reference date uses distinct day/month/year values so ambiguous or lossy
            // formats are rejected by the round-trip check.
            var sample = new DateTime(2026, 12, 18);
            var formatted = sample.ToString(format, CultureInfo.InvariantCulture);
            return !string.IsNullOrWhiteSpace(formatted) &&
                   DateTime.TryParseExact(formatted, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) &&
                   parsed.Date == sample.Date;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
