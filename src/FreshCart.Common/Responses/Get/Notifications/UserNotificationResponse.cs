namespace FreshCart.Common.Responses.Get.Notifications;

/// <summary>Dedicated response contract for UserNotification.</summary>
public sealed class UserNotificationResponse
{
    public Guid? ProductId { get; set; }

    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime? ReadAt { get; set; }

    public DateTime CreatedOn { get; set; }
}
