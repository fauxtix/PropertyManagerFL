using FluentValidation;
using PropertyManagerFL.Core.Entities;

namespace PropertyManagerFL.Application.Validator
{
    public class CategoriaDespesaValidator : AbstractValidator<CategoriaDespesa>
    {
        public CategoriaDespesaValidator()
        {
            RuleFor(p => p.Descricao)
                .NotNull()
                .NotEmpty().WithMessage("ValDescricaoObrigatoria")
                .Length(2, 256).WithMessage("ValDescricaoTamanho")
                // implementar em validação à parte
                //.Must(NotExistInDatabase).WithMessage("{PropertyName} já existe na base de dados")
                .Must(BeAValidDescricao).WithMessage("ValDescricaoCaracteresInvalidos");

        }

        #region Custom Validators
        protected bool BeAValidDescricao(string descricao)
        {
            descricao = descricao.Replace("'", " ").Replace("-", "").Replace(" ", "");
            return descricao.All(char.IsLetter);
        }
        #endregion
    }
}
