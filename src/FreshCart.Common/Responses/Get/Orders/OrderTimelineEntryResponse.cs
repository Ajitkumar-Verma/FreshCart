namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for OrderTimelineEntry.</summary>
public sealed class OrderTimelineEntryResponse
{
    public Guid Id { get; set; }

    public Guid? ShopOrderId { get; set; }

    public byte Status { get; set; }

    public DateTime CreatedOn { get; set; }

    public string? ChangedByDisplayName { get; set; }

    public string? CustomerNote { get; set; }
}
