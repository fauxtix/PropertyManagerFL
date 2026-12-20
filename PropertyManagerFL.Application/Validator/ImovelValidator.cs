using FluentValidation;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.Imoveis;

namespace PropertyManagerFL.Application.Validator
{
    public class ImovelValidator : AbstractValidator<ImovelVM>
    {
        public ImovelValidator()
        {
            RuleFor(p => p.Descricao)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelDescricaoObrigatoria")
                .Length(4, 60).WithMessage("ValImovelDescricaoTamanho");
            RuleFor(p => p.Morada)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelMoradaObrigatoria")
                .MaximumLength(60).WithMessage("ValImovelMoradaTamanho");
            RuleFor(p => p.AnoConstrucao)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelAnoConstrucaoObrigatorio")
                .Length(4).WithMessage("ValAnoQuatroDigitos")
                .Must(BeAValidYear).WithMessage("ValAnoInvalido");
            RuleFor(p => p.Numero)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelNumeroPortaObrigatorio");
            RuleFor(p => p.CodPst)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelCodPostalObrigatorio")
                .Length(4).WithMessage("ValImovelCodPostalQuatroDigitos")
                .Must(BeANumber).WithMessage("ValImovelCodPostalNumerico");
            RuleFor(p => p.CodPstEx)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelSubCodPostalObrigatorio")
                .Length(3).WithMessage("ValImovelSubCodPostalTresDigitos")
                .Must(BeANumber).WithMessage("ValImovelCodPostalNumerico");
            RuleFor(p => p.FreguesiaImovel)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelFreguesiaObrigatoria");
            RuleFor(p => p.ConcelhoImovel)
                .NotNull()
                .NotEmpty().WithMessage("ValImovelConcelhoObrigatorio");
            RuleFor(p => p.Conservacao)
                .NotNull().WithMessage("ValImovelConservacaoObrigatoria");
            RuleFor(p => p.DataUltimaInspecaoGas)
                .Must(BeAValidDate).WithMessage("ValImovelDataInspecaoGasInvalida")
                .LessThan(x => DateTime.Today)
                .WithMessage("ValImovelDataInspecaoGasInvalida");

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

        protected bool BeANumber(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsDigit);
        }

        protected bool BeAValidDescription(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsLetterOrDigit);
        }

        #endregion
    }
}
