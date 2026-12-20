using FluentValidation;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.Fracoes;

namespace PropertyManagerFL.Application.Validator;

public class FracaoValidator : AbstractValidator<FracaoVM>
{
    public FracaoValidator()
    {
        RuleFor(p => p.Descricao)
            .NotNull().NotEmpty().WithMessage("ValFracaoDescricaoObrigatoria")
            .Length(5, 60).WithMessage("ValFracaoDescricaoTamanho");
        RuleFor(p => p.Andar)
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoAndarObrigatorio");
        RuleFor(p => p.Lado)
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoLadoObrigatorio");
        RuleFor(p => p.Matriz)
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoMatrizObrigatoria")
            .Length(4, 8).WithMessage("ValFracaoMatrizTamanho");
        RuleFor(p => p.AnoUltAvaliacao)
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoAnoAvaliacaoObrigatorio")
            .Length(4).WithMessage("ValAnoQuatroDigitos")
            .Must(BeAValidYear).WithMessage("ValAnoInvalido");
        RuleFor(p => p.LicencaHabitacao)
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoLicencaHabitacaoObrigatoria");
        RuleFor(p => p.DataEmissaoLicencaHabitacao)
            .Must(BeAValidDate).WithMessage("ValFracaoDataLicencaInvalida")
            .LessThan(x => DateTime.Today)
            .WithMessage("ValFracaoDataLicencaInvalida");
        RuleFor(p => p.Id_TipoPropriedade)
            .NotNull()
            .GreaterThan(0).WithMessage("ValFracaoTipoPropriedadeObrigatorio");
        RuleFor(p => p.Tipologia)
            .NotNull()
            .GreaterThan(0).WithMessage("ValFracaoTipologiaObrigatoria");
        RuleFor(p => p.Id_Imovel)
            .NotNull()
            .GreaterThan(0).WithMessage("ValFracaoImovelObrigatorio");
        RuleFor(p => p.Situacao)
            .NotNull()
            .GreaterThan(0).WithMessage("ValFracaoSituacaoObrigatoria");
        RuleFor(p => p.Conservacao)
            .NotNull()
            .GreaterThan(0).WithMessage("ValFracaoConservacaoObrigatoria");
        RuleFor(p => p.AreaBrutaPrivativa) // area bruta privativa
            .NotNull()
            .NotEmpty().WithMessage("ValFracaoAreaPrivativaObrigatoria")
            .GreaterThan(0).WithMessage("ValFracaoAreaPrivativaPositiva")
            .GreaterThan(p => p.AreaBrutaDependente).WithMessage("ValFracaoAreaPrivativaMaiorDependente");
        RuleFor(p => p.AreaBrutaDependente) // area bruta dependente
            .NotNull()
            .GreaterThanOrEqualTo(0).WithMessage("ValFracaoAreaDependenteNegativa")
            .LessThan(p => p.AreaBrutaPrivativa).WithMessage("ValFracaoAreaDependenteMenorPrivativa");
        RuleFor(p => p.ValorUltAvaliacao)
            .NotNull().NotEmpty().GreaterThan(0).WithMessage("ValFracaoValorAvaliacaoInvalido");
        RuleFor(p => p.ID_CertificadoEnergetico)
            .NotNull().WithMessage("ValFracaoCertificadoEnergeticoObrigatorio");

        // insurance data
            RuleFor(p => p!.Apolice!.Apolice)
                .NotEmpty()
                .NotNull().NotEmpty().WithMessage("ValFracaoApoliceObrigatoria")
                .When(p => p.Apolice is not null);
            RuleFor(p => p!.Apolice!.Premio)
                .GreaterThan(0).WithMessage("ValFracaoPremioApoliceObrigatorio")
                .When(p => p.Apolice is not null);
    }


    #region Custom Validators
    protected bool BeAValidYear(string year)
    {
        if (DataFormat.IsInteger(year))
        {
            int iAno = DataFormat.GetInteger(year);
            return iAno > 1900 && iAno <= DateTime.Today.Year;
        }

        return false;
    }
    protected bool BeAValidDate(DateTime date)
    {
        return DataFormat.IsValidDate(date);
    }

    protected bool BeAValidDescription(string descricao)
    {
        descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
        return descricao.All(char.IsDigit);
    }

    #endregion
}
