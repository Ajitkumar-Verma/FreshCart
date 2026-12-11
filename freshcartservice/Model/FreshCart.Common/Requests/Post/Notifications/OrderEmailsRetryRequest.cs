namespace FreshCart.Common.Requests.Post.Notifications;

/// <summary>Route values accepted by OrderEmails.Retry.</summary>
public sealed class OrderEmailsRetryRequest
{
    public Guid EmailId { get; set; }
}
