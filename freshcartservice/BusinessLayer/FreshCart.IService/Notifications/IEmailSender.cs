namespace FreshCart.IService.Notifications;
public interface IEmailSender
{
    /// <summary>Sends a plain-text message through the configured mail transport.</summary>
    /// <param name="recipient">Recipient.</param>
    /// <param name="subject">Subject.</param>
    /// <param name="body">Body.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default);
}
