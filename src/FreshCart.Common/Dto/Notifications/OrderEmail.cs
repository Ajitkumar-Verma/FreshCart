namespace FreshCart.Common.Dto.Notifications;

/// <summary>Dedicated dto contract for OrderEmail.</summary>
public sealed class OrderEmail
{
    public Guid Id { get; set; }

    public Guid OrderId { get; set; }

    public Guid UserId { get; set; }

    public string Recipient { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public byte Status { get; set; }

    public int Attempts { get; set; }

    public int ManualRetryCount { get; set; }

    public string? LastManualRetryByDisplayName { get; set; }

    public DateTime? LastManualRetryOn { get; set; }

    public Guid? LeaseToken { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? SentAt { get; set; }
}
