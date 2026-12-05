using PropertyManagerFL.Application.Formatting;
using Syncfusion.DocIO.DLS;

namespace PropertyManagerFL.Api.Helpers;

/// <summary>
/// Marca as versões traduzidas das cartas e contratos como traduções de
/// cortesia. A versão portuguesa é a única que prevalece e, por isso, não leva
/// marca de água nem rodapé de aviso.
/// </summary>
public static class CourtesyTranslation
{
    /// <summary>
    /// Indica se a cultura corresponde a uma tradução de cortesia (não PT).
    /// Culturas desconhecidas caem em português e não são marcadas.
    /// </summary>
    public static bool RequiresNotice(string? cultureName)
        => DocumentCulture.GetCultureInfo(cultureName).TwoLetterISOLanguageName != "pt";

    /// <summary>
    /// Aplica a marca de água e o rodapé de cortesia ao documento, quando a
    /// cultura não é portuguesa. Em português não faz nada.
    /// </summary>
    public static void Apply(WordDocument document, string? cultureName)
    {
        ArgumentNullException.ThrowIfNull(document);

        if (!RequiresNotice(cultureName))
        {
            return;
        }

        var notice = Notice.ForCulture(cultureName);

        document.Watermark = new TextWatermark(notice.Watermark, "Arial", 400f, 120f)
        {
            Size = 28,
            Layout = WatermarkLayout.Diagonal,
            Semitransparent = true
        };

        foreach (IWSection section in document.Sections)
        {
            var footer = section.HeadersFooters.Footer;
            var alreadyMarked = false;
            foreach (WParagraph existing in footer.Paragraphs)
            {
                if (existing.Text.Contains(notice.Footer, StringComparison.Ordinal))
                {
                    alreadyMarked = true;
                    break;
                }
            }

            if (alreadyMarked)
            {
                continue;
            }

            var paragraph = footer.AddParagraph();
            paragraph.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Center;
            var range = paragraph.AppendText(notice.Footer);
            range.CharacterFormat.FontSize = 8;
            range.CharacterFormat.Italic = true;
        }
    }

    private readonly record struct Notice(string Watermark, string Footer)
    {
        public static Notice ForCulture(string? cultureName)
            => DocumentCulture.GetCultureInfo(cultureName).TwoLetterISOLanguageName switch
            {
                "es" => new Notice(
                    "TRADUCCIÓN DE CORTESÍA",
                    "Traducción de cortesía. En caso de discrepancia, prevalece la versión portuguesa."),
                "fr" => new Notice(
                    "TRADUCTION DE COURTOISIE",
                    "Traduction de courtoisie. En cas de divergence, la version portugaise prévaut."),
                _ => new Notice(
                    "COURTESY TRANSLATION",
                    "Courtesy translation. In case of discrepancy, the Portuguese version prevails.")
            };
    }
}
