namespace FreshCart.Common.Requests.Delete.Marketplace;

/// <summary>Route values accepted by DeliveryConfiguration.DeleteSlot.</summary>
public sealed class DeleteDeliverySlotRequest
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid SlotId { get; set; }
}
