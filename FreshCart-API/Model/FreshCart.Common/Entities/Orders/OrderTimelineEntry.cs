namespace FreshCart.Common.Entities.Orders;
public sealed class OrderTimelineEntry
{
    public Guid Id { get; set; }

    public Guid? ShopOrderId { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ChangedByDisplayName { get; set; }

    public string? CustomerNote { get; set; }
}
