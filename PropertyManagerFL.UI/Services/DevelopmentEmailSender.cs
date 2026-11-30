using EmailService;
using System.ComponentModel.DataAnnotations;

namespace PropertyManagerFL.UI.Services;

/// <summary>
/// Em Development não há servidor SMTP: o e-mail é escrito no log em vez de ser
/// enviado. O registo continua a funcionar porque a página de confirmação mostra
/// o link diretamente.
/// </summary>
public sealed class DevelopmentEmailSender : IEmailSender
{
    private readonly ILogger<DevelopmentEmailSender> _logger;

    public DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger)
    {
        _logger = logger;
    }

    public bool IsValidEmail(string email)
    {
        return new EmailAddressAttribute().IsValid(email);
    }

    public Task SendEmailAsync(Message message)
    {
        var recipients = message.To is null
            ? string.Empty
            : string.Join(", ", message.To.Select(mailbox => mailbox.Address));

        _logger.LogInformation(
            "Development e-mail not sent via SMTP. To: {Recipients}; Subject: {Subject}; Attachments: {AttachmentCount}; Content: {Content}",
            recipients,
            message.Subject,
            message.Attachments?.Count ?? 0,
            message.Content);

        return Task.CompletedTask;
    }
}
