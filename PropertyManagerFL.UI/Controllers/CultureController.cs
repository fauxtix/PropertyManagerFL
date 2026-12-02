using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using PropertyManagerFL.UI.Services;

[Route("[controller]/[action]")]
public class CultureController : Controller
{
    public IActionResult SetCulture(string culture, string redirectUri)
    {
        if (culture != null)
        {
            var effectiveCulture = CultureHelper.GetEffectiveCultureName(culture);
            HttpContext.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(
                    new RequestCulture(effectiveCulture)));
        }
        return LocalRedirect(redirectUri);
    }
}