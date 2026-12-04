using Microsoft.AspNetCore.Localization;

namespace PropertyManagerFL.UI.Services;

/// <summary>
/// Cookie que guarda o idioma escolhido. Tem de ser persistente: um cookie de
/// sessão desaparece quando o browser fecha e o arranque seguinte volta ao
/// idioma do browser (Accept-Language) em vez de <c>ApplicationSettings.DefaultLanguage</c>.
/// </summary>
public static class CultureCookie
{
    public static CookieOptions CreateOptions(HttpRequest request) => CreateOptions(request.IsHttps);

    public static CookieOptions CreateOptions(bool isHttps) => new()
    {
        Path = "/",
        Expires = DateTimeOffset.UtcNow.AddYears(1),
        IsEssential = true,
        SameSite = SameSiteMode.Lax,
        Secure = isHttps
    };

    public static string CreateValue(string? language) =>
        CookieRequestCultureProvider.MakeCookieValue(
            new RequestCulture(CultureHelper.GetEffectiveCultureName(language)));
}
