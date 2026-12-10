namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for ShopCheckoutSelection.</summary>
public sealed class CheckoutDirectDirectCheckoutShopCheckoutSelectionRequest
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid DeliverySlotId { get; set; }

    public DateOnly DeliveryDate { get; set; }
}
