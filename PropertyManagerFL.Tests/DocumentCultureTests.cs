using System.Globalization;
using PropertyManagerFL.Application.Formatting;

namespace PropertyManagerFL.Tests;

public class DocumentCultureTests
{
    [Theory]
    [InlineData("pt-PT", "Portugues")]
    [InlineData("pt", "Portugues")]
    [InlineData("en-US", "Ingles")]
    [InlineData("fr", "Frances")]
    [InlineData("es", "Espanhol")]
    [InlineData("", "")]
    [InlineData(null, "")]
    [InlineData("de-DE", "")]
    public void GetTemplateSuffix_MapsSupportedCultures(string? culture, string expected)
    {
        Assert.Equal(expected, DocumentCulture.GetTemplateSuffix(culture));
    }

    [Theory]
    [InlineData("CartaAtualizacaoRendas.dotx", "pt-PT", "CartaAtualizacaoRendas_Portugues.dotx")]
    [InlineData("CartaAtualizacaoRendas.dotx", "en-US", "CartaAtualizacaoRendas_Ingles.dotx")]
    [InlineData("CartaAtualizacaoRendas.dotx", "fr", "CartaAtualizacaoRendas_Frances.dotx")]
    [InlineData("CartaAtualizacaoRendas.dotx", "es", "CartaAtualizacaoRendas_Espanhol.dotx")]
    [InlineData("CartaAtualizacaoRendas_Ingles.dotx", "pt-PT", "CartaAtualizacaoRendas_Portugues.dotx")]
    [InlineData("CartaAtualizacaoRendas.dotx", "de-DE", "CartaAtualizacaoRendas.dotx")]
    public void ResolveTemplateName_AppliesCultureSuffix(string template, string culture, string expected)
    {
        Assert.Equal(expected, DocumentCulture.ResolveTemplateName(template, culture));
    }

    [Fact]
    public void GetCultureInfo_FallsBackToPortugueseForInvalidCulture()
    {
        Assert.Equal("pt-PT", DocumentCulture.GetCultureInfo("cuda-ext").Name);
        Assert.Equal("pt-PT", DocumentCulture.GetCultureInfo(null).Name);
        Assert.Equal("en-US", DocumentCulture.GetCultureInfo("en-US").Name);
        Assert.Equal("fr-FR", DocumentCulture.GetCultureInfo("fr").Name);
        Assert.Equal("es-ES", DocumentCulture.GetCultureInfo("es").Name);
    }

    [Theory]
    [InlineData("en-US", "$")]
    [InlineData("pt-PT", "€")]
    [InlineData("fr", "€")]
    [InlineData("es", "€")]
    public void GetCultureInfo_FormatsCurrencyForTheSelectedCulture(string culture, string symbol)
    {
        var formatted = 1234.5m.ToString("C2", DocumentCulture.GetCultureInfo(culture));

        Assert.Contains(symbol, formatted);
    }
}
