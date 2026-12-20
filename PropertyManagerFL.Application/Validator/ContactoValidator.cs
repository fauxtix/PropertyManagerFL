using FluentValidation;
using PropertyManagerFL.Core.Entities;
using PropertyManagerFL.Application.ViewModels.Contactos;

namespace PropertyManagerFL.Application.Validator
{
    public class ContactoValidator : AbstractValidator<ContactoVM>
    {
        public ContactoValidator()
        {
            RuleFor(p => p.Nome)
                .NotNull()
                .NotEmpty().WithMessage("ValNomeObrigatorio")
                .When(x => x.Nome!= "")
                    .Length(5, 60).WithMessage("ValNomeTamanho")
                // implementar em validação à parte
                //.Must(NotExistInDatabase).WithMessage("{PropertyName} já existe na base de dados")
                .Must(BeAValidDescription).WithMessage("ValNomeCaracteresInvalidos");

            RuleFor(p => p.Morada)
                .NotNull()
                .NotEmpty().WithMessage("ValMoradaObrigatoria")
                .When(x => x.Morada != "")
                    .Length(5, 60).WithMessage("ValMoradaTamanho")
                // implementar em validação à parte
                //.Must(NotExistInDatabase).WithMessage("{PropertyName} já existe na base de dados")
                .Must(BeAValidDescription).WithMessage("ValMoradaCaracteresInvalidos");

            RuleFor(p => p.Contacto)
                .NotNull()
                .NotEmpty().WithMessage("ValContactoObrigatorio")
                .When(p=>p.Contacto != "")
                    .Length(9).WithMessage("ValContactoNoveDigitos")
                .Must(BeAValidContact).WithMessage("ValContactoNumerico");

            RuleFor(p => p.eMail)
                .EmailAddress()
                .When(p => !string.IsNullOrEmpty(p.eMail))
                    .WithMessage("ValEmailInvalido");
        }

        #region Custom Validators

        protected bool BeAValidContact(string contacto)
        {
            return contacto.All(char.IsDigit);
        }

        protected bool BeAValidDescription(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsLetterOrDigit);
        }

        #endregion
    }
}
