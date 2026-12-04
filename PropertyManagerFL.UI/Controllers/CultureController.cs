using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.UI.Services;

[Route("[controller]/[action]")]
public class CultureController : Controller
{
    public IActionResult SetCulture(string culture, string redirectUri)
    {
        if (!string.IsNullOrWhiteSpace(culture))
        {
            HttpContext.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CultureCookie.CreateValue(culture),
                CultureCookie.CreateOptions(HttpContext.Request));
        }
        return LocalRedirect(redirectUri);
    }
}