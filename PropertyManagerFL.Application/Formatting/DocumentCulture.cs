using System.Globalization;
using System.IO;

namespace PropertyManagerFL.Application.Formatting
{
    /// <summary>
    /// Cultura usada na geração de documentos. O idioma escolhido pelo utilizador tem de determinar
    /// ao mesmo tempo o sufixo do template (.dotx) e a formatação dos valores enviados no mail merge.
    /// </summary>
    public static class DocumentCulture
    {
        public const string DefaultCultureName = "pt-PT";

        private static readonly string[] CultureSuffixes =
        {
            "_Portugues", "_Portuguese", "_Português",
            "_Ingles", "_English", "_Inglês",
            "_Frances", "_French", "_Francês",
            "_Espanhol", "_Espanol", "_Spanish"
        };

        public static CultureInfo GetCultureInfo(string? cultureName)
        {
            var name = cultureName?.Trim() ?? string.Empty;

            // Só existem modelos de cartas nos quatro idiomas suportados (ver GetTemplateSuffix), por isso
            // tudo o resto tem de cair no português. Não basta apanhar CultureNotFoundException: no Linux/ICU
            // um nome bem formado mas desconhecido (ex.: "cuda-ext") cria uma cultura em vez de lançar
            // exceção, e o comportamento divergia entre Windows (PT) e o CI (cultura inventada).
            // A UI usa culturas neutras ("fr", "es"); sem região, .NET apresenta "¤" em vez de "€".
            if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return CultureInfo.GetCultureInfo("en-US");
            if (name.StartsWith("fr", StringComparison.OrdinalIgnoreCase)) return CultureInfo.GetCultureInfo("fr-FR");
            if (name.StartsWith("es", StringComparison.OrdinalIgnoreCase)) return CultureInfo.GetCultureInfo("es-ES");

            return CultureInfo.GetCultureInfo(DefaultCultureName);
        }

        /// <summary>
        /// Devolve o sufixo do ficheiro de template para a cultura indicada.
        /// String vazia quando a cultura não é reconhecida (mantém-se o nome base).
        /// </summary>
        public static string GetTemplateSuffix(string? cultureName)
        {
            var culture = cultureName?.Trim() ?? string.Empty;

            if (culture.StartsWith("pt", StringComparison.OrdinalIgnoreCase)) return "Portugues";
            if (culture.StartsWith("en", StringComparison.OrdinalIgnoreCase)) return "Ingles";
            if (culture.StartsWith("fr", StringComparison.OrdinalIgnoreCase)) return "Frances";
            if (culture.StartsWith("es", StringComparison.OrdinalIgnoreCase)) return "Espanhol";

            return string.Empty;
        }

        /// <summary>
        /// Normaliza o nome do template: remove qualquer sufixo de idioma e aplica o da cultura atual.
        /// Ex.: CartaAtualizacaoRendas.dotx + en-US → CartaAtualizacaoRendas_Ingles.dotx.
        /// </summary>
        public static string ResolveTemplateName(string? wordDocument, string? cultureName)
        {
            var fileName = (wordDocument ?? string.Empty).Trim();
            if (fileName.Length == 0)
                return string.Empty;

            var extension = Path.GetExtension(fileName);
            var baseName = Path.GetFileNameWithoutExtension(fileName);

            foreach (var suffix in CultureSuffixes)
            {
                if (baseName.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    baseName = baseName[..^suffix.Length];
                    break;
                }
            }

            var cultureSuffix = GetTemplateSuffix(cultureName);
            return string.IsNullOrEmpty(cultureSuffix)
                ? baseName + extension
                : $"{baseName}_{cultureSuffix}{extension}";
        }
    }
}
