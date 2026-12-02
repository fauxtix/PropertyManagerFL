using Microsoft.Extensions.Configuration;
using PropertyManagerFL.Application.Validator;

namespace PropertyManagerFL.Tests;

public class TenantValidationSettingsTests
{
    [Fact]
    public void UsesDefaultsWhenConfigurationIsMissing()
    {
        var configuration = new ConfigurationBuilder().Build();

        Assert.Equal(TenantValidationSettings.DefaultMinAnnualIRS, TenantValidationSettings.GetMinAnnualIRS(configuration));
        Assert.Equal(TenantValidationSettings.DefaultMinMonthlyIncome, TenantValidationSettings.GetMinMonthlyIncome(configuration));
    }

    [Fact]
    public void ReadsConfiguredValues()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AppSettings:TenantValidation:MinAnnualIRS"] = "18000.50",
                ["AppSettings:TenantValidation:MinMonthlyIncome"] = "900"
            })
            .Build();

        Assert.Equal(18000.50m, TenantValidationSettings.GetMinAnnualIRS(configuration));
        Assert.Equal(900m, TenantValidationSettings.GetMinMonthlyIncome(configuration));
    }

    [Fact]
    public void FallsBackForInvalidOrNonPositiveValues()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["AppSettings:TenantValidation:MinAnnualIRS"] = "not-a-number",
                ["AppSettings:TenantValidation:MinMonthlyIncome"] = "0"
            })
            .Build();

        Assert.Equal(TenantValidationSettings.DefaultMinAnnualIRS, TenantValidationSettings.GetMinAnnualIRS(configuration));
        Assert.Equal(TenantValidationSettings.DefaultMinMonthlyIncome, TenantValidationSettings.GetMinMonthlyIncome(configuration));
    }
}
