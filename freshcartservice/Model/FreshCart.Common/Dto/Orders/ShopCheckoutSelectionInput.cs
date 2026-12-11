namespace FreshCart.Common.Dto.Orders;
public sealed class ShopCheckoutSelectionInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid DeliverySlotId { get; set; }

    public DateOnly DeliveryDate { get; set; }
}
