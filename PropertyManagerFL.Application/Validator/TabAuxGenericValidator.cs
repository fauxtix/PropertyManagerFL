using FluentValidation;
using System.Dynamic;

namespace PropertyManagerFL.Application.Validator
{
    public class TabAuxGenericValidator<T> : AbstractValidator<T>
    {
        public TabAuxGenericValidator()
        {
            var sDescriptionField = "Descricao";

            RuleFor(p => ItemTextValue(p, sDescriptionField).ToString())
                .NotEmpty().NotNull().WithMessage("ValDescricaoObrigatoria")
                .Length(2, 100).WithMessage("ValTabelaAuxDescricaoTamanho");
        }

        private string ItemTextValue(T Item, string sDescription)
        {
            if (Item is IDictionary<string, object> dictionary_object)
            {
                
                return dictionary_object[sDescription]?.ToString() ?? string.Empty;
            }
            else
            {
                string? DescriptionField = GetFieldNames()[1];

                var output = Item!.GetType()
                .GetProperty(DescriptionField)!
                .GetValue(Item, null);

                string? sRet = output == null ? "" : output.ToString();
                return sRet!;
            }
        }

        protected string[] GetFieldNames() // not expando...
        {
            var tipo = typeof(T);
            var p = tipo.GetProperties();

            string[] fieldNames = typeof(T)
            .GetProperties()
            .Select(p => p.Name)
            .ToArray();

            return fieldNames;
        }
    }
}
