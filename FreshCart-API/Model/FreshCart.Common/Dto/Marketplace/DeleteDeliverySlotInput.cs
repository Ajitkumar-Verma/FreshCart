namespace FreshCart.Common.Dto.Marketplace;

/// <summary>Application input for DeliveryConfiguration.DeleteSlot.</summary>
public sealed class DeleteDeliverySlotInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid SlotId { get; set; }
}
