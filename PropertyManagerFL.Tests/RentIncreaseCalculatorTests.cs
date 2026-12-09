using PropertyManagerFLApplication.Utilities;

namespace PropertyManagerFL.Tests;

public class RentIncreaseCalculatorTests
{
    [Fact]
    public void Apply_400euros_With2027Coefficient_KeepsCents()
    {
        // 400 x 1,0256 = 410,24 (o float da BD é 1,0255999565124512)
        Assert.Equal(410.24m, RentIncreaseCalculator.Apply(400m, 1.0256f));
    }

    [Fact]
    public void Apply_400euros_With2026Coefficient_KeepsCents()
    {
        // 400 x 1,0224 = 408,96 (antes era truncado para 408)
        Assert.Equal(408.96m, RentIncreaseCalculator.Apply(400m, 1.0224f));
    }

    [Fact]
    public void Apply_600euros_With2027Coefficient_KeepsCents()
    {
        Assert.Equal(615.36m, RentIncreaseCalculator.Apply(600m, 1.0256f));
    }

    [Fact]
    public void Apply_275euros_With2027Coefficient_KeepsCents()
    {
        Assert.Equal(282.04m, RentIncreaseCalculator.Apply(275m, 1.0256f));
    }

    [Fact]
    public void Apply_400euros_With10299Coefficient_UsesAllDecimals()
    {
        // 400 x 1,0299 = 411,96 (não 1,02 nem 408)
        Assert.Equal(411.96m, RentIncreaseCalculator.Apply(400m, 1.0299f));
    }

    [Fact]
    public void CoefficientPercent_With10299_Returns299Percent()
    {
        Assert.Equal(2.99m, RentIncreaseCalculator.CoefficientPercent(1.0299f));
    }

    [Fact]
    public void Apply_400euros_WithFiveDecimalCoefficient_UsesFiveDecimals()
    {
        // 400 x 1,02245 = 408,98
        Assert.Equal(408.98m, RentIncreaseCalculator.Apply(400m, 1.02245f));
    }

    [Fact]
    public void Apply_RoundsHalfCentAwayFromZero()
    {
        // 100 x 1,00005 = 100,005 -> 100,01
        Assert.Equal(100.01m, RentIncreaseCalculator.Apply(100m, 1.00005f));
    }

    [Fact]
    public void NormalizeCoefficient_RemovesFloatNoise()
    {
        Assert.Equal(1.0256m, RentIncreaseCalculator.NormalizeCoefficient(1.0255999565124512f));
    }

    [Fact]
    public void NormalizeCoefficient_KeepsFiveDecimals()
    {
        Assert.Equal(1.01995m, RentIncreaseCalculator.NormalizeCoefficient(1.01995f));
    }

    [Fact]
    public void CoefficientPercent_ReturnsIncreasePercentage()
    {
        Assert.Equal(2.56m, RentIncreaseCalculator.CoefficientPercent(1.0256f));
    }

    [Fact]
    public void CoefficientPercent_SupportsDecrease()
    {
        // 2021: 0,9997
        Assert.Equal(-0.03m, RentIncreaseCalculator.CoefficientPercent(0.9997f));
    }
}
