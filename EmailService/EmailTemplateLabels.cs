using System.Globalization;

namespace EmailService;

/// <summary>
/// Rótulos fixos do template de e-mail, localizados pela cultura da interface.
/// </summary>
public static class EmailTemplateLabels
{
    public sealed record Labels(string Greeting, string Subject, string Description);

    public static Labels ForCulture(CultureInfo? culture = null)
    {
        var language = (culture ?? CultureInfo.CurrentUICulture).TwoLetterISOLanguageName.ToLowerInvariant();
        return language switch
        {
            "en" => new Labels("Dear", "Subject", "Description"),
            "es" => new Labels("Estimado(a)", "Asunto", "Descripción"),
            "fr" => new Labels("Bonjour", "Objet", "Description"),
            _ => new Labels("Exmo(a) Senhor(a)", "Assunto", "Descrição")
        };
    }
}
