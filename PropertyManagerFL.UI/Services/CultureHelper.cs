using System.Globalization;

namespace PropertyManagerFL.UI.Services;

/// <summary>
/// Resolves the culture used by the UI. Monetary values use the currency
/// symbol of the active language: EN uses $, while PT, FR and ES use €.
/// </summary>
public static class CultureHelper
{
    public static CultureInfo ResolveCulture(string? language)
    {
        var cultureName = NormalizeLanguage(language);

        try
        {
            return (CultureInfo)CultureInfo.GetCultureInfo(cultureName).Clone();
        }
        catch (CultureNotFoundException)
        {
            return (CultureInfo)CultureInfo.GetCultureInfo("pt-PT").Clone();
        }
    }

    public static CultureInfo GetCurrencyCulture(string? language)
    {
        var culture = ResolveCulture(language);

        // The neutral fr/es cultures use the generic currency sign (¤) in .NET.
        // Use their specific cultures so the euro symbol and local separators apply.
        if (culture.Name == "fr")
        {
            culture = (CultureInfo)CultureInfo.GetCultureInfo("fr-FR").Clone();
        }
        else if (culture.Name == "es")
        {
            culture = (CultureInfo)CultureInfo.GetCultureInfo("es-ES").Clone();
        }

        if (culture.TwoLetterISOLanguageName is "pt" or "fr" or "es")
        {
            culture.NumberFormat.CurrencySymbol = "€";
        }

        return culture;
    }

    public static void ApplyCulture(string? language)
    {
        var culture = GetCurrencyCulture(language);

        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
    }

    public static string GetEffectiveCultureName(string? language) =>
        GetCurrencyCulture(language).Name;

    private static string NormalizeLanguage(string? language)
    {
        var code = language?.Trim().ToLowerInvariant();

        if (string.IsNullOrWhiteSpace(code))
        {
            return "pt-PT";
        }

        return code switch
        {
            "pt" or "pt-pt" => "pt-PT",
            "en" or "en-us" => "en-US",
            "es" => "es",
            "fr" => "fr",
            _ when code.StartsWith("pt-", StringComparison.Ordinal) => "pt-PT",
            _ when code.StartsWith("en-", StringComparison.Ordinal) => "en-US",
            _ when code.StartsWith("es-", StringComparison.Ordinal) => "es",
            _ when code.StartsWith("fr-", StringComparison.Ordinal) => "fr",
            _ => "pt-PT"
        };
    }
}
