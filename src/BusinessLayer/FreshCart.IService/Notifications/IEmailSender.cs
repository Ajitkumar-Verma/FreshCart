namespace FreshCart.IService.Notifications;

public interface IEmailSender
{

    /// <summary>Sends a plain-text message through the configured mail transport.</summary>
    Task SendAsync(string recipient, string subject, string body, CancellationToken cancellationToken = default);
}
