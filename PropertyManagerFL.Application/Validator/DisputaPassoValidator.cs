using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Application.Validator
{
    /// <summary>
    /// Regras dos passos de um litígio. As mensagens são chaves de recursos
    /// (ver <see cref="DisputaValidator"/>).
    /// </summary>
    public class DisputaPassoValidator : AbstractValidator<DisputaPassoVM>
    {
        public DisputaPassoValidator()
        {
            RuleFor(p => p.Id_Disputa)
                .GreaterThan(0).WithMessage("ValPassoDisputaObrigatoria");

            RuleFor(p => p.Descricao)
                .NotEmpty().WithMessage("ValPassoDescricaoObrigatoria")
                .MaximumLength(1000).WithMessage("ValPassoDescricaoMaximo");

            RuleFor(p => p.Data)
                .NotEmpty().WithMessage("ValPassoDataObrigatoria");

            RuleFor(p => p.Data)
                .GreaterThanOrEqualTo(p => p.DataInicioDisputa!.Value)
                .WithMessage("ValPassoDataAntesInicio")
                .When(p => p.DataInicioDisputa.HasValue && p.Data != default);

            RuleFor(p => p.Tipo)
                .InclusiveBetween((byte)1, (byte)5).WithMessage("ValPassoTipoInvalido");
        }
    }
}
