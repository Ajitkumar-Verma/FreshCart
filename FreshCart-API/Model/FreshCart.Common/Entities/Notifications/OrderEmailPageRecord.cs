using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Notifications;
/// <summary>One row of the order email page procedure.</summary>
public sealed class OrderEmailPageRecord : PagedRecord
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
