namespace FreshCart.Common.Orders;

public sealed class CheckoutIdentityPayload
{
    public Guid AddressId { get; set; }

    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }

    public IReadOnlyList<ShopCheckoutSelection> Shops { get; set; } = Array.Empty<ShopCheckoutSelection>();

    public DirectPurchaseRequest? Item { get; set; }
}
