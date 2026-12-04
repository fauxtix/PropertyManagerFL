using Microsoft.AspNetCore.Http;
using PropertyManagerFL.UI.Services;

namespace PropertyManagerFL.Tests;

public class CultureHelperTests
{
    [Theory]
    [InlineData("pt-PT", "pt-PT")]
    [InlineData("pt", "pt-PT")]
    [InlineData("en-US", "en-US")]
    [InlineData("en", "en-US")]
    [InlineData("es", "es-ES")]
    [InlineData("fr", "fr-FR")]
    [InlineData("cuda-ext", "pt-PT")]
    [InlineData(null, "pt-PT")]
    [InlineData("", "pt-PT")]
    public void GetEffectiveCultureName_MapsSupportedLanguages(string? language, string expected)
        => Assert.Equal(expected, CultureHelper.GetEffectiveCultureName(language));

    [Fact]
    public void CultureCookie_IsPersistentAndValidForTheWholeApp()
    {
        var options = CultureCookie.CreateOptions(isHttps: true);

        Assert.Equal("/", options.Path);
        Assert.True(options.Expires >= DateTimeOffset.UtcNow.AddMonths(11));
        Assert.True(options.Secure);
        Assert.True(options.IsEssential);
        Assert.Equal(SameSiteMode.Lax, options.SameSite);
    }

    [Fact]
    public void CultureCookie_IsNotSecureOverHttp()
        => Assert.False(CultureCookie.CreateOptions(isHttps: false).Secure);
}
