using System.Globalization;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.UI.Pages.LetterTemplates;

namespace PropertyManagerFL.Tests;

public class ValorPorExtensoTests
{
    [Theory]
    [InlineData("pt-PT", "0", "Zero Euros")]
    [InlineData("pt-PT", "1", "Um Euro")]
    [InlineData("pt-PT", "2", "Dois Euros")]
    [InlineData("pt-PT", "1.50", "Um Euro e Cinquenta Cêntimos")]
    [InlineData("pt-PT", "0.50", "Cinquenta Cêntimos")]
    [InlineData("pt-PT", "21", "Vinte e Um Euros")]
    [InlineData("pt-PT", "100", "Cem Euros")]
    [InlineData("pt-PT", "101", "Cento e Um Euros")]
    [InlineData("pt-PT", "650", "Seiscentos e Cinquenta Euros")]
    [InlineData("pt-PT", "1000", "Mil Euros")]
    [InlineData("pt-PT", "1001", "Mil e Um Euros")]
    [InlineData("pt-PT", "1300", "Mil e Trezentos Euros")]
    [InlineData("pt-PT", "1000000", "Um Milhão Euros")]
    [InlineData("es-ES", "0", "Cero euros")]
    [InlineData("es-ES", "1", "Un euro")]
    [InlineData("es-ES", "1.50", "Un euro con cincuenta céntimos")]
    [InlineData("es-ES", "0.50", "Cincuenta céntimos")]
    [InlineData("es-ES", "21", "Veintiún euros")]
    [InlineData("es-ES", "80", "Ochenta euros")]
    [InlineData("es-ES", "81", "Ochenta y un euros")]
    [InlineData("es-ES", "100", "Cien euros")]
    [InlineData("es-ES", "101", "Ciento un euros")]
    [InlineData("es-ES", "200", "Doscientos euros")]
    [InlineData("es-ES", "650", "Seiscientos cincuenta euros")]
    [InlineData("es-ES", "1000", "Mil euros")]
    [InlineData("es-ES", "1001", "Mil un euros")]
    [InlineData("es-ES", "1300", "Mil trescientos euros")]
    [InlineData("es-ES", "1000000", "Un millón de euros")]
    [InlineData("es-ES", "2000000", "Dos millones de euros")]
    [InlineData("es-ES", "1234.56", "Mil doscientos treinta y cuatro euros con cincuenta y seis céntimos")]
    [InlineData("fr-FR", "0", "Zéro euro")]
    [InlineData("fr-FR", "1", "Un euro")]
    [InlineData("fr-FR", "1.50", "Un euro et cinquante centimes")]
    [InlineData("fr-FR", "0.50", "Cinquante centimes")]
    [InlineData("fr-FR", "21", "Vingt et un euros")]
    [InlineData("fr-FR", "71", "Soixante et onze euros")]
    [InlineData("fr-FR", "80", "Quatre-vingts euros")]
    [InlineData("fr-FR", "81", "Quatre-vingt-un euros")]
    [InlineData("fr-FR", "100", "Cent euros")]
    [InlineData("fr-FR", "101", "Cent un euros")]
    [InlineData("fr-FR", "200", "Deux cents euros")]
    [InlineData("fr-FR", "201", "Deux cent un euros")]
    [InlineData("fr-FR", "650", "Six cent cinquante euros")]
    [InlineData("fr-FR", "1000", "Mille euros")]
    [InlineData("fr-FR", "1001", "Mille un euros")]
    [InlineData("fr-FR", "1300", "Mille trois cents euros")]
    [InlineData("fr-FR", "1000000", "Un million d'euros")]
    [InlineData("fr-FR", "2000000", "Deux millions d'euros")]
    [InlineData("fr-FR", "1234.56", "Mille deux cent trente-quatre euros et cinquante-six centimes")]
    [InlineData("en-US", "0", "Zero euros")]
    [InlineData("en-US", "1", "One euro")]
    [InlineData("en-US", "1.50", "One euro and fifty cents")]
    [InlineData("en-US", "0.50", "Fifty cents")]
    [InlineData("en-US", "21", "Twenty-one euros")]
    [InlineData("en-US", "80", "Eighty euros")]
    [InlineData("en-US", "81", "Eighty-one euros")]
    [InlineData("en-US", "100", "One hundred euros")]
    [InlineData("en-US", "101", "One hundred and one euros")]
    [InlineData("en-US", "200", "Two hundred euros")]
    [InlineData("en-US", "650", "Six hundred and fifty euros")]
    [InlineData("en-US", "1000", "One thousand euros")]
    [InlineData("en-US", "1001", "One thousand and one euros")]
    [InlineData("en-US", "1300", "One thousand three hundred euros")]
    [InlineData("en-US", "1000000", "One million euros")]
    [InlineData("en-US", "2000000", "Two million euros")]
    [InlineData("en-US", "1234.56", "One thousand two hundred and thirty-four euros and fifty-six cents")]
    public void ToEuro_UsesTheDocumentLanguage(string cultureName, string value, string expected)
    {
        var amount = decimal.Parse(value, CultureInfo.InvariantCulture);

        Assert.Equal(expected, ValorPorExtenso.ToEuro(amount, cultureName));
    }

    [Theory]
    [InlineData("de-DE")]
    [InlineData(null)]
    public void ToEuro_FallsBackToPortugueseForUnsupportedCultures(string? cultureName)
    {
        Assert.Equal("Dois Euros", ValorPorExtenso.ToEuro(2m, cultureName));
    }

    [Theory]
    [InlineData("pt-PT", "Seiscentos e Cinquenta Euros", "Seiscentos e Sessenta e Três Euros", "Mil e Trezentos Euros")]
    [InlineData("es-ES", "Seiscientos cincuenta euros", "Seiscientos sesenta y tres euros", "Mil trescientos euros")]
    [InlineData("fr-FR", "Six cent cinquante euros", "Six cent soixante-trois euros", "Mille trois cents euros")]
    [InlineData("en-US", "Six hundred and fifty euros", "Six hundred and sixty-three euros", "One thousand three hundred euros")]
    public void PreviewSampleValues_UseThePreviewCulture(
        string cultureName,
        string valorRendaExtenso,
        string extensoNovoValor,
        string valorExtenso)
    {
        Assert.Equal(valorRendaExtenso, MergeFieldSampleValues.For("ValorRendaExtenso", cultureName));
        Assert.Equal(extensoNovoValor, MergeFieldSampleValues.For("ExtensoNovoValor", cultureName));
        Assert.Equal(valorExtenso, MergeFieldSampleValues.For("ValorExtenso", cultureName));
    }

    [Theory]
    [InlineData("pt-PT", "Março e Abril de 2026")]
    [InlineData("es-ES", "Marzo y Abril de 2026")]
    [InlineData("fr-FR", "Mars et Avril 2026")]
    [InlineData("en-US", "March and April 2026")]
    public void PreviewSampleValues_UseThePreviewCultureForDueMonths(string cultureName, string expected)
    {
        Assert.Equal(expected, MergeFieldSampleValues.For("RendasEmAtraso", cultureName));
    }

    [Theory]
    [InlineData("pt-PT", "2026-03-01", 2, "Março e Abril de 2026")]
    [InlineData("es-ES", "2026-03-01", 2, "Marzo y Abril de 2026")]
    [InlineData("fr-FR", "2026-03-01", 2, "Mars et Avril 2026")]
    [InlineData("en-US", "2026-03-01", 2, "March and April 2026")]
    [InlineData("pt-PT", "2026-08-01", 1, "Agosto de 2026")]
    [InlineData("en-US", "2026-08-01", 1, "August 2026")]
    [InlineData("pt-PT", "2026-11-01", 3, "Novembro, Dezembro e Janeiro de 2026")]
    public void FormatDueMonths_UsesTheDocumentLanguage(
        string cultureName,
        string firstMonth,
        int monthsDue,
        string expected)
    {
        var culture = DocumentCulture.GetCultureInfo(cultureName);
        var date = DateTime.Parse(firstMonth, CultureInfo.InvariantCulture);

        Assert.Equal(expected, LetterText.FormatDueMonths(date, monthsDue, culture));
    }
}
