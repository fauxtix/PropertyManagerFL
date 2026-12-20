using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Despesas;

namespace PropertyManagerFL.Application.Validator
{
    public class DespesaValidator : AbstractValidator<DespesaVM>
    {
        public DespesaValidator()
        {
            RuleFor(p => p.ID_CategoriaDespesa)
                .NotNull()
                .GreaterThan(0).WithMessage("ValDespesaCategoriaObrigatoria");
            RuleFor(p => p.ID_TipoDespesa)
                .NotNull()
                .GreaterThan(0).WithMessage("ValDespesaTipoObrigatorio");
            RuleFor(p => p.Valor_Pago)
                .NotNull()
                .NotEmpty().WithMessage("ValDespesaValorObrigatorio")
                .GreaterThan(0).WithMessage("ValDespesaValorPositivo");
            RuleFor(p=>p.DataMovimento)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("ValDespesaDataInvalida");
        }


        #region Custom Validators

        #endregion
    }
}
