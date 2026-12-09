namespace PropertyManagerFLApplication.Utilities;

/// <summary>
/// Cálculo do novo valor de renda a partir do coeficiente anual de atualização.
/// O coeficiente é guardado como <c>float</c> na base de dados (ex.: 1,0256 lê-se
/// 1,0255999565124512), pelo que tem de ser normalizado antes de ser aplicado.
/// O resultado é arredondado ao cêntimo — nunca truncado ao euro inteiro.
/// </summary>
public static class RentIncreaseCalculator
{
    /// <summary>Casas decimais aceites para o coeficiente (igual ao editor de coeficientes).</summary>
    public const int CoefficientDecimals = 5;

    /// <summary>Normaliza o coeficiente guardado como <c>float</c>, eliminando o ruído binário.</summary>
    public static decimal NormalizeCoefficient(float coefficient) =>
        Math.Round((decimal)coefficient, CoefficientDecimals);

    /// <summary>Normaliza um coeficiente já decimal (ex.: vindo de configuração ou de um teste).</summary>
    public static decimal NormalizeCoefficient(decimal coefficient) =>
        Math.Round(coefficient, CoefficientDecimals);

    /// <summary>
    /// Aplica o coeficiente à renda atual e arredonda ao cêntimo.
    /// Ex.: 400 € x 1,0256 = 410,24 €; 400 € x 1,0224 = 408,96 €.
    /// </summary>
    public static decimal Apply(decimal currentRent, float coefficient) =>
        Math.Round(currentRent * NormalizeCoefficient(coefficient), 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Aplica um coeficiente decimal e arredonda ao cêntimo.
    /// </summary>
    public static decimal Apply(decimal currentRent, decimal coefficient) =>
        Math.Round(currentRent * NormalizeCoefficient(coefficient), 2, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Percentagem de aumento correspondente ao coeficiente (ex.: 1,0256 -> 2,56).
    /// </summary>
    public static decimal CoefficientPercent(float coefficient) =>
        Math.Round((NormalizeCoefficient(coefficient) - 1m) * 100m, 2, MidpointRounding.AwayFromZero);
}
