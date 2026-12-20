using FluentValidation;
using Microsoft.Extensions.Configuration;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.Application.ViewModels.Inquilinos;
using System.Globalization;

namespace PropertyManagerFL.Application.Validator
{
    public class InquilinoValidator : AbstractValidator<InquilinoVMEx>
    {
        private readonly decimal _minAnnualIRS;
        private readonly decimal _minMonthlyIncome;

        public InquilinoValidator(IConfiguration configuration)
        {
            _minAnnualIRS = TenantValidationSettings.GetMinAnnualIRS(configuration);
            _minMonthlyIncome = TenantValidationSettings.GetMinMonthlyIncome(configuration);

            RuleFor(p => p.Nome)
                .NotNull()
                .NotEmpty().WithMessage("ValNomeObrigatorio")
                .Length(5, 60).WithMessage("ValNomeTamanho")
                // implementar em validação à parte
                .Must(BeAValidDescription).WithMessage("ValNomeCaracteresInvalidos");

            RuleFor(m => m.Contacto1)
                .NotEmpty().WithMessage("ValContactoObrigatorio")
                .Unless(m => !string.IsNullOrEmpty(m.Contacto2));
            RuleFor(m => m.Contacto2).
                NotEmpty().WithMessage("ValContactoObrigatorio")
                .Unless(m => !string.IsNullOrEmpty(m.Contacto1));

            RuleFor(m => m.NIF)
                .NotEmpty().WithMessage("ValNifObrigatorio")
                .Length(9).WithMessage("ValNifTamanho")
                .Must(BeAValidNIF).WithMessage("ValNifInvalido");

            RuleFor(m => m.Identificacao)
                .NotNull()
                .NotEmpty().WithMessage("ValIdentificacaoObrigatoria");

            RuleFor(p => p.eMail)
                .EmailAddress()
                .When(p => !string.IsNullOrEmpty(p.eMail))
                .WithMessage("ValEmailInvalido");

            RuleFor(p => p.IRSAnual)
                .NotNull()
                .NotEmpty().WithMessage("ValIrsAnualObrigatorio")
                .GreaterThan(_minAnnualIRS)
                .WithMessage("ValIrsAnualMinimo")
                 .When(p => p.Settings.ComprovativoIRS);
           
            RuleFor(p => p.Vencimento)
                .NotNull()
                .NotEmpty().WithMessage("ValVencimentoMensalObrigatorio")
                .GreaterThan(_minMonthlyIncome)
                .WithMessage("ValVencimentoMensalMinimo")
                .When(p => p.Settings.ComprovativoReciboVencimento);

            RuleFor(p => p.DataNascimento)
                .Must(BeAValidDate).WithMessage("ValDataNascimentoInvalida")
                .LessThan(x => DateTime.Today)
                .WithMessage("ValDataNascimentoInvalida");

            //RuleFor(p => p.ValidadeCC)
            //    .Must(BeAValidDate).WithMessage("Validade do C.C inválida.")
            //    .LessThan(x => DateTime.Today)
            //    .WithMessage("Validade do C.C inválida.");
        }


        #region Custom Validators

        protected bool BeAValidDate(DateTime date)
        {
            return DataFormat.IsValidDate(date);
        }

        private bool BeAValidNIF(string sNIF)
        {
            if (sNIF.Length != 9)
                return false;

            bool bRet = false;
            string[] s = new string[9];
            string Ss = null!;
            string C = null!;
            int i = 0;
            long checkDigit = 0;

            s[0] = Convert.ToString(sNIF[0]);
            s[1] = Convert.ToString(sNIF[1]);
            s[2] = Convert.ToString(sNIF[2]);
            s[3] = Convert.ToString(sNIF[3]);
            s[4] = Convert.ToString(sNIF[4]);
            s[5] = Convert.ToString(sNIF[5]);
            s[6] = Convert.ToString(sNIF[6]);
            s[7] = Convert.ToString(sNIF[7]);
            s[8] = Convert.ToString(sNIF[8]);

            C = s[0];
            if (s[0] == "1" || s[0] == "2" || s[0] == "5" || s[0] == "6" || s[0] == "9")
            {
                checkDigit = Convert.ToInt32(C) * 9;
                for (i = 2; i <= 8; i++)
                {
                    checkDigit = checkDigit + (Convert.ToInt32(s[i - 1]) * (10 - i));
                }
                checkDigit = 11 - (checkDigit % 11);
                if ((checkDigit >= 10))
                    checkDigit = 0;
                Ss = s[0] + s[1] + s[2] + s[3] + s[4] + s[5] + s[6] + s[7] + s[8];
                if ((checkDigit == Convert.ToInt32(s[8])))
                    bRet = true;
            }

            return bRet;
        }

        protected bool BeAValidDescription(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsLetterOrDigit);
        }

        #endregion
    }
}
