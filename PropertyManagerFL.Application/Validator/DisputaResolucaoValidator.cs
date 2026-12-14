using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Application.Validator
{
    /// <summary>
    /// Regras de fecho de um litígio: a data de resolução tem de ser coerente com o
    /// início do processo e com o último passo registado. As mensagens são chaves de
    /// recursos (ver <see cref="DisputaValidator"/>).
    /// </summary>
    public class DisputaResolucaoValidator : AbstractValidator<DisputaVM>
    {
        public DisputaResolucaoValidator()
        {
            RuleFor(p => p.DataResolucao)
                .NotNull().WithMessage("ValResolucaoDataObrigatoria");

            RuleFor(p => p.DataResolucao)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("ValResolucaoDataFutura")
                .When(p => p.DataResolucao.HasValue);

            RuleFor(p => p.DataResolucao)
                .GreaterThanOrEqualTo(p => p.DataInicio)
                .WithMessage("ValResolucaoAntesInicio")
                .When(p => p.DataResolucao.HasValue && p.DataInicio != default);

            RuleFor(p => p.DataResolucao)
                .GreaterThanOrEqualTo(p => p.DataUltimoPasso!.Value)
                .WithMessage("ValResolucaoAntesUltimoPasso")
                .When(p => p.DataResolucao.HasValue && p.DataUltimoPasso.HasValue);
        }
    }
}
