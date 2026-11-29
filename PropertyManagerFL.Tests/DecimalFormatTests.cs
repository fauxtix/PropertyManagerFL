using System.Globalization;
using PropertyManagerFL.Application.Formatting;

namespace PropertyManagerFL.Tests;

public class DecimalFormatTests
{
    [Theory]
    [InlineData("1234.56", 1234.56)]
    [InlineData("1234,56", 1234.56)]
    [InlineData("1.0199", 1.0199)]
    [InlineData("1,0199", 1.0199)]
    [InlineData("0", 0)]
    public void TryParseDecimal_AcceptsBothSeparators(string input, double expected)
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            var parsed = DecimalFormat.TryParseDecimal(input, out var result);

            Assert.True(parsed);
            Assert.Equal((decimal)expected, result);
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("1.234.56")]
    public void TryParseDecimal_RejectsInvalidValues(string input)
    {
        Assert.False(DecimalFormat.TryParseDecimal(input, out _));
    }

    [Fact]
    public void ToInvariantString_UsesDotForDecimalSeparator()
    {
        var previousCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pt-PT");

            Assert.Equal("550.50", DecimalFormat.ToInvariantString(550.50m));
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }
}
