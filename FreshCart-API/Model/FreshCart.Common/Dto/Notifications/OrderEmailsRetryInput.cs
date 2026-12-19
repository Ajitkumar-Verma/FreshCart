namespace FreshCart.Common.Dto.Notifications;

/// <summary>Application input for OrderEmails.Retry.</summary>
public sealed class OrderEmailsRetryInput
{
    public Guid EmailId { get; set; }
}
