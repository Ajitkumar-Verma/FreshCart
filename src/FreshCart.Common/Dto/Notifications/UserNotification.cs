namespace FreshCart.Common.Dto.Notifications;

/// <summary>Dedicated dto contract for UserNotification.</summary>
public sealed class UserNotification
{
    public Guid? ProductId { get; set; }

    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime? ReadAt { get; set; }

    public DateTime CreatedOn { get; set; }
}
