namespace FreshCart.Common.Requests.Put.Notifications;

/// <summary>Route values accepted by Notifications.MarkRead.</summary>
public sealed class NotificationMarkReadRequest
{
    public Guid NotificationId { get; set; }
}
