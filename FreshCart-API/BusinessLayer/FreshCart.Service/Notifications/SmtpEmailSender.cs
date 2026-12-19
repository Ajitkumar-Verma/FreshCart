using System.Net;
using System.Net.Mail;
using FreshCart.Common.Configuration;
using FreshCart.IService.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Notifications;
public sealed class SmtpEmailSender(IOptions<SmtpOptions> options, ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private readonly SmtpOptions _settings = options.Value;

    public async Task SendAsync(string recipient, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(_settings.Host) || string.IsNullOrWhiteSpace(_settings.FromAddress))
        {
            logger.LogWarning("SMTP is not configured; email to {Recipient} was skipped.", recipient);

            return;
        }

        using var client = new SmtpClient(_settings.Host, _settings.Port)
        {
            EnableSsl = _settings.EnableSsl,
            Credentials = string.IsNullOrWhiteSpace(_settings.UserName) ? CredentialCache.DefaultNetworkCredentials : new NetworkCredential(_settings.UserName, _settings.Password)
        };
        using var message = new MailMessage
        {
            From = new MailAddress(_settings.FromAddress, _settings.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        message.To.Add(new MailAddress(recipient));
        await client.SendMailAsync(message);
    }
}
