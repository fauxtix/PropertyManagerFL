using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Recebimentos;

namespace PropertyManagerFL.Application.Validator
{
    public class RecebimentoValidator : AbstractValidator<RecebimentoVM>
    {
        public RecebimentoValidator()
        {
            RuleFor(p => p.ID_TipoRecebimento)
                .NotNull().WithMessage("ValRecebimentoTipoObrigatorio");
            RuleFor(p => p.ID_Propriedade)
                .NotNull().NotEmpty()
                .GreaterThan(0).WithMessage("ValRecebimentoFracaoObrigatoria");
            RuleFor(p => p.ValorRecebido)
                .NotNull()
                .NotEmpty().WithMessage("ValRecebimentoValorObrigatorio")
                .GreaterThanOrEqualTo(0).WithMessage("ValRecebimentoValorPositivo");
            RuleFor(p => p.ValorRecebido)
                .NotNull()
                .NotEmpty().WithMessage("ValRecebimentoValorObrigatorio")
                .LessThanOrEqualTo(p=>p.ValorPrevisto).WithMessage("ValRecebimentoValorInferiorRenda")
                .When(p=>p.Renda);
        }


        #region Custom Validators

        #endregion
    }
}
