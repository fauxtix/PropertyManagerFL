using Microsoft.Extensions.Configuration;
using System.Globalization;

namespace PropertyManagerFL.Application.Validator;

/// <summary>
/// Limites de rendimento usados na validação de inquilinos e fiadores.
/// São regras internas da aplicação e devem ser revistas anualmente.
/// </summary>
public static class TenantValidationSettings
{
    public const decimal DefaultMinAnnualIRS = 15000m;
    public const decimal DefaultMinMonthlyIncome = 750m;

    public static decimal GetMinAnnualIRS(IConfiguration configuration) =>
        ReadPositiveDecimal(
            configuration["AppSettings:TenantValidation:MinAnnualIRS"],
            DefaultMinAnnualIRS);

    public static decimal GetMinMonthlyIncome(IConfiguration configuration) =>
        ReadPositiveDecimal(
            configuration["AppSettings:TenantValidation:MinMonthlyIncome"],
            DefaultMinMonthlyIncome);

    private static decimal ReadPositiveDecimal(string? rawValue, decimal fallback)
    {
        return decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value > 0
            ? value
            : fallback;
    }
}
