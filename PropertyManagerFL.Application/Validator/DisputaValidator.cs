using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Disputas;

namespace PropertyManagerFL.Application.Validator
{
    /// <summary>
    /// Regras do litígio (dados do processo).
    /// </summary>
    /// <remarks>
    /// As mensagens são chaves de recursos de <c>UI/Resources/App*.resx</c>. O Application
    /// não referencia o UI, por isso a tradução é feita na camada que consome
    /// <c>IValidationService</c> (ver <see cref="DisputaPassoValidator"/> e
    /// <see cref="DisputaResolucaoValidator"/>). No litígio, <c>Notas</c> (Observações) é
    /// opcional: só o limite técnico da coluna é validado. O arrendamento é opcional
    /// (dossier pós-contrato); a fração e a categoria são obrigatórias.
    /// </remarks>
    public class DisputaValidator : AbstractValidator<DisputaVM>
    {
        public DisputaValidator()
        {
            RuleFor(p => p.Id_Fracao)
                .GreaterThan(0).WithMessage("ValLitigioFracaoObrigatoria");

            RuleFor(p => p.Id_Categoria)
                .NotNull().WithMessage("ValLitigioCategoriaObrigatoria")
                .GreaterThan(0).WithMessage("ValLitigioCategoriaObrigatoria")
                .When(p => p.Id == 0);

            RuleFor(p => p.Motivo)
                .NotEmpty().WithMessage("ValLitigioMotivoObrigatorio")
                .MaximumLength(200).WithMessage("ValLitigioMotivoMaximo");

            RuleFor(p => p.Notas)
                .MaximumLength(2000).WithMessage("ValLitigioNotasMaximo")
                .When(p => !string.IsNullOrEmpty(p.Notas));

            RuleFor(p => p.DataInicio)
                .NotEmpty().WithMessage("ValLitigioDataObrigatoria");

            RuleFor(p => p.DataInicio)
                .LessThanOrEqualTo(DateTime.Today).WithMessage("ValLitigioDataFutura")
                .When(p => p.DataInicio != default);

            RuleFor(p => p.DataInicio)
                .GreaterThanOrEqualTo(p => p.DataInicioArrendamento!.Value)
                .WithMessage("ValLitigioDataAntesArrendamento")
                .When(p => p.DataInicioArrendamento.HasValue && p.DataInicio != default);

            RuleFor(p => p.DataInicio)
                .LessThanOrEqualTo(p => p.DataPrimeiroPasso!.Value)
                .WithMessage("ValLitigioDepoisPrimeiroPasso")
                .When(p => p.DataPrimeiroPasso.HasValue && p.DataInicio != default);

            RuleFor(p => p.Estado)
                .InclusiveBetween((byte)1, (byte)4).WithMessage("ValLitigioEstadoInvalido");
        }
    }
}
