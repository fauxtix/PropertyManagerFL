using FluentValidation;
using PropertyManagerFL.Application.ViewModels.Documentos;

namespace PropertyManagerFL.Application.Validator
{
    public class DocumentoValidator : AbstractValidator<DocumentoVM>
    {
        public DocumentoValidator()
        {
            RuleFor(p => p.Title)
                .NotNull()
                .NotEmpty().WithMessage("ValDocumentoTituloObrigatorio")
                .When(x => x.Description != "")
                .Length(5, 256).WithMessage("ValDocumentoTituloTamanho");

            RuleFor(p => p.Description)
                .NotNull()
                .NotEmpty().WithMessage("ValDocumentoDescricaoObrigatoria")
                .When(x => x.Title != "").
                MinimumLength(5).WithMessage("ValDocumentoDescricaoTamanhoMinimo");
            RuleFor(p => p.URL)
                .NotNull()
                .NotEmpty().WithMessage("ValDocumentoFicheiroObrigatorio");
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
