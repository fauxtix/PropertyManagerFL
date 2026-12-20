using Microsoft.Extensions.Localization;

namespace PropertyManagerFL.UI.Services;

/// <summary>
/// Resolve chaves de recursos devolvidas pelos validadores (Application) e por erros da API
/// contra os recursos da UI. Mensagens que não sejam chaves são devolvidas tal como estão.
/// </summary>
public static class MessageLocalizer
{
    public static string Localize(IStringLocalizer<App> localizer, string? message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return message ?? string.Empty;

        var localized = localizer[message];
        return localized.ResourceNotFound ? message : localized.Value;
    }

    public static List<string> LocalizeAll(IStringLocalizer<App> localizer, List<string>? messages)
    {
        if (messages is null)
            return null!;

        return messages.Select(message => Localize(localizer, message)).ToList();
    }
}
