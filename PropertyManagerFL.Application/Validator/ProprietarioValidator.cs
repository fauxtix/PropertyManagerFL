using FluentValidation;
using PropertyManagerFL.Application.Formatting;
using PropertyManagerFL.Application.ViewModels.Proprietarios;
using System.Text;
using System.Text.RegularExpressions;

namespace PropertyManagerFL.Application.Validator
{
    /// <summary>
    /// Dados do senhorio (registo único). As mensagens são chaves de recursos de
    /// <c>UI/Resources/App*.resx</c>; a UI resolve-as com <c>IStringLocalizer&lt;App&gt;</c>
    /// antes de mostrar o diálogo de validação.
    /// </summary>
    public class ProprietarioValidator : AbstractValidator<ProprietarioVM>
    {
        private static readonly Regex IbanPattern = new(@"^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$", RegexOptions.Compiled);

        public ProprietarioValidator()
        {
            RuleFor(p => p.Nome)
                .NotEmpty().WithMessage("ValProprietarioNomeObrigatorio");
            RuleFor(p => p.Nome)
                .Length(5, 60).WithMessage("ValProprietarioNomeTamanho")
                .When(p => !string.IsNullOrWhiteSpace(p.Nome));
            RuleFor(p => p.Nome)
                .Must(BeAValidDescription).WithMessage("ValProprietarioNomeCaracteresInvalidos")
                .When(p => !string.IsNullOrWhiteSpace(p.Nome));

            RuleFor(m => m.NIF)
                .NotEmpty().WithMessage("ValProprietarioNifObrigatorio");
            RuleFor(m => m.NIF)
                .Length(9).WithMessage("ValProprietarioNifTamanho")
                .When(m => !string.IsNullOrWhiteSpace(m.NIF));
            RuleFor(m => m.NIF)
                .Must(BeAValidNIF).WithMessage("ValProprietarioNifInvalido")
                .When(m => !string.IsNullOrWhiteSpace(m.NIF));

            RuleFor(p => p.Morada)
                .NotEmpty().WithMessage("ValProprietarioMoradaObrigatoria");
            RuleFor(p => p.Morada)
                .MaximumLength(60).WithMessage("ValProprietarioMoradaMax")
                .When(p => !string.IsNullOrWhiteSpace(p.Morada));

            // O código postal é usado tal como o utilizador o escreve no bloco remetente
            // das cartas/contratos (pode incluir a localidade, ex.: "2870-348 Montijo").
            // Só é exigido que não fique vazio; o formato é da responsabilidade do utilizador.
            RuleFor(p => p.CodPostal)
                .NotEmpty().WithMessage("ValProprietarioCodPostalObrigatorio");

            RuleFor(m => m.Identificacao)
                .NotEmpty().WithMessage("ValProprietarioIdentificacaoObrigatoria");
            RuleFor(m => m.Identificacao)
                .MaximumLength(75).WithMessage("ValProprietarioIdentificacaoMax")
                .When(m => !string.IsNullOrWhiteSpace(m.Identificacao));

            RuleFor(p => p.eMail)
                .EmailAddress().WithMessage("ValProprietarioEmailInvalido")
                .When(p => !string.IsNullOrWhiteSpace(p.eMail));
            RuleFor(p => p.eMail)
                .MaximumLength(128).WithMessage("ValProprietarioEmailMax")
                .When(p => !string.IsNullOrWhiteSpace(p.eMail));

            RuleFor(p => p.Contacto)
                .MaximumLength(20).WithMessage("ValProprietarioContactoMax")
                .When(p => !string.IsNullOrWhiteSpace(p.Contacto));

            RuleFor(p => p.Naturalidade)
                .NotEmpty().WithMessage("ValProprietarioNaturalidadeObrigatoria");
            RuleFor(p => p.Naturalidade)
                .MaximumLength(50).WithMessage("ValProprietarioNaturalidadeMax")
                .When(p => !string.IsNullOrWhiteSpace(p.Naturalidade));

            RuleFor(p => p.ID_EstadoCivil)
                .GreaterThan(0).WithMessage("ValProprietarioEstadoCivilObrigatorio");

            RuleFor(p => p.DataNascimento)
                .NotEqual(default(DateTime)).WithMessage("ValProprietarioDataNascimentoObrigatoria");
            RuleFor(p => p.DataNascimento)
                .Must(BeAValidDate).WithMessage("ValProprietarioDataNascimentoInvalida")
                .When(p => p.DataNascimento != default);
            RuleFor(p => p.DataNascimento)
                .LessThan(x => DateTime.Today).WithMessage("ValProprietarioDataNascimentoFutura")
                .When(p => p.DataNascimento != default);

            RuleFor(p => p.ValidadeCC)
                .NotEqual(default(DateTime)).WithMessage("ValProprietarioValidadeCCObrigatoria");
            RuleFor(p => p.ValidadeCC)
                .Must(BeAValidDocumentDate).WithMessage("ValProprietarioValidadeCCInvalida")
                .When(p => p.ValidadeCC != default);

            RuleFor(p => p.IBAN)
                .Must(BeAValidIban).WithMessage("ValProprietarioIbanInvalido")
                .When(p => !string.IsNullOrWhiteSpace(p.IBAN));
        }


        #region Custom Validators

        protected bool BeAValidDate(DateTime date)
        {
            bool result = true;
            if (date == DateTime.MinValue)
            {
                result = false;
            }
            else if ((DateTime.Now.Year - date.Year) > 100)
            {
                result = false;
            }
            else
                result = DataFormat.IsValidDate(date);

            return result;
        }

        /// <summary>
        /// Validade do documento de identificação: apenas exige uma data válida
        /// (documentos já caducados continuam a poder ser guardados/editados).
        /// </summary>
        private static bool BeAValidDocumentDate(DateTime date)
        {
            return date != DateTime.MinValue && DataFormat.IsValidDate(date);
        }

        private static bool BeAValidIban(string? iban)
        {
            if (string.IsNullOrWhiteSpace(iban))
                return true;

            var normalized = Regex.Replace(iban, @"\s+", "").ToUpperInvariant();
            if (!IbanPattern.IsMatch(normalized))
                return false;

            var rearranged = normalized[4..] + normalized[..4];
            var digits = new StringBuilder();
            foreach (var ch in rearranged)
            {
                if (char.IsLetter(ch))
                    digits.Append(ch - 'A' + 10);
                else
                    digits.Append(ch);
            }

            var remainder = 0;
            foreach (var ch in digits.ToString())
            {
                remainder = (remainder * 10 + (ch - '0')) % 97;
            }

            return remainder == 1;
        }

        private bool BeAValidNIF(string sNIF)
        {
            if (sNIF.Length != 9) return false;
            if(DataFormat.IsNumeric(sNIF) == false)
            {
                return false;
            }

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

            if (sNIF.Length == 9)
            {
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
