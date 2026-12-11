namespace FreshCart.Common.Dto.Notifications;

/// <summary>Application input for Notifications.MarkRead.</summary>
public sealed class NotificationMarkReadInput
{
    public Guid NotificationId { get; set; }
}
