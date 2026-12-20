using FluentValidation;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.Arrendamentos;

namespace PropertyManagerFL.Application.Validator
{
    public class ArrendamentoValidator : AbstractValidator<ArrendamentoVM>
    {
        public ArrendamentoValidator()
        {
            RuleFor(p => p.ID_Inquilino)
                .NotNull()
                .GreaterThan(0).WithMessage("ValArrendamentoInquilinoObrigatorio");
            RuleFor(p => p.ID_Fracao)
                .NotNull()
                .GreaterThan(0).WithMessage("ValArrendamentoFracaoObrigatoria");
            RuleFor(p => p.Valor_Renda)
                .NotNull()
                .NotEmpty().WithMessage("ValArrendamentoRendaObrigatoria")
                .GreaterThan(0).WithMessage("ValArrendamentoRendaPositiva");
            RuleFor(p => p.Prazo_Meses)
                .NotNull()
                .GreaterThan(0).WithMessage("ValArrendamentoPrazoPositivo");
            RuleFor(p => p.Data_Inicio)
                .Must(BeAValidDate).WithMessage("ValArrendamentoDataInicioInvalida")
                .LessThan(p => p.Data_Fim);
            RuleFor(p => p.Data_Inicio)
                .Must(BeAValidDate).WithMessage("ValArrendamentoDataInicioNovoInvalida")
                .GreaterThanOrEqualTo(DateTime.Now)
                .When(p => p.ArrendamentoNovo);
            RuleFor(p => p.Data_Inicio)
                .Must(BeAValidDate).WithMessage("ValArrendamentoDataInicioExistenteInvalida")
                .LessThan(DateTime.Now)
                .When(p => p.ArrendamentoNovo == false);
            RuleFor(p => p.Data_Fim)
                .Must(BeAValidDate).WithMessage("ValArrendamentoDataFimInvalida")
                .GreaterThan(p => p.Data_Inicio.AddMonths(12));
            RuleFor(p => p.FormaPagamento)
                .NotNull()
                .GreaterThan(0).WithMessage("ValArrendamentoFormaPagamentoObrigatoria");
            RuleFor(p => p.LeiVigente).NotNull().NotEmpty().WithMessage("ValArrendamentoLeiVigenteObrigatoria"); // 03/2023
        }


        #region Custom Validators
        protected bool BeANumber(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsDigit);
        }

        protected bool BeAValidDate(DateTime date)
        {
            return DataFormat.IsValidDate(date);
        }
        #endregion
    }
}
