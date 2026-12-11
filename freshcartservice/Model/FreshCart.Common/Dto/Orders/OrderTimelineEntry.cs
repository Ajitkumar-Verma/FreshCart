namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for OrderTimelineEntry.</summary>
public sealed class OrderTimelineEntry
{
    public Guid Id { get; set; }

    public Guid? ShopOrderId { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ChangedByDisplayName { get; set; }

    public string? CustomerNote { get; set; }
}
