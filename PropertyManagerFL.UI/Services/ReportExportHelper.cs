using System.Globalization;
using System.Text;

namespace PropertyManagerFL.UI.Services;

public static class ReportExportHelper
{
    public static string MonthAbbreviation(int month)
    {
        if (month is < 1 or > 12) return string.Empty;
        var culture = CultureInfo.CurrentUICulture;
        var name = culture.DateTimeFormat.GetAbbreviatedMonthName(month).TrimEnd('.');
        return culture.TextInfo.ToTitleCase(name);
    }

    public static string FormatDate(DateTime data) =>
        data == default ? string.Empty : data.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string FormatDecimal(decimal value) =>
        value.ToString("0.00", CultureInfo.CurrentCulture);

    public static string EscapeCsv(string? value, string separator = ";")
    {
        var text = value ?? string.Empty;
        if (text.Length > 0 && IsFormulaStart(text[0]) && !LooksLikeNumberOrDate(text))
            text = "'" + text;

        if (text.Contains(separator, StringComparison.Ordinal) || text.Contains('"') || text.Contains('\r') || text.Contains('\n'))
            return $"\"{text.Replace("\"", "\"\"")}\"";
        return text;
    }

    private static bool IsFormulaStart(char c) => c is '=' or '+' or '-' or '@' or '\t' or '\r';

    private static bool LooksLikeNumberOrDate(string text) =>
        System.Text.RegularExpressions.Regex.IsMatch(text, @"^-?\d+([.,]\d+)?$") ||
        System.Text.RegularExpressions.Regex.IsMatch(text, @"^\d{2}/\d{2}/\d{4}(\s+\d{2}:\d{2})?$");

    public static string BuildCsvLine(IEnumerable<string?> fields, string separator = ";") =>
        string.Join(separator, fields.Select(f => EscapeCsv(f, separator)));

    public static string CsvHeaderWithBom(string csv) => "\uFEFF" + csv;

    public static string SanitizeFileName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "exportacao";
        var invalid = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder();
        foreach (var c in name.Trim())
            sb.Append(invalid.Contains(c) || char.IsWhiteSpace(c) ? '_' : c);
        return sb.ToString();
    }
}
