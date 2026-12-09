namespace PropertyManagerFL.Application.ViewModels.Inquilinos
{
    /// <summary>
    /// Resultado do diálogo de atualização de renda: novo valor e ano de referência
    /// do coeficiente aplicado. <see cref="NewValue"/> = -1 significa cancelamento.
    /// </summary>
    public sealed record RentUpdateSelection(decimal NewValue, int ReferenceYear);
}
