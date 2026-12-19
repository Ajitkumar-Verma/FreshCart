namespace FreshCart.IService.Notifications;
/// <summary>Delivers a single email message through the configured transport.</summary>
public interface IEmailSender
{
    /// <summary>Sends a plain-text message through the configured mail transport.</summary>
    /// <param name="recipient">Recipient.</param>
    /// <param name="subject">Subject.</param>
    /// <param name="body">Body.</param>
    /// <returns>The operation result.</returns>
    Task SendAsync(string recipient, string subject, string body);
}
