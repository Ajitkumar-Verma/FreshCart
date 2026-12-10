namespace FreshCart.Common.Orders;

public sealed class CheckoutIdentityPayload
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingDefault)]
    public int RewardPoints { get; set; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<Guid>? SelectedProductVariantIds { get; set; }

    public Guid AddressId { get; set; }

    public string? CouponCode { get; set; }

    public byte PaymentMethod { get; set; }

    public IReadOnlyList<ShopCheckoutSelection> Shops { get; set; } = Array.Empty<ShopCheckoutSelection>();

    public DirectPurchaseRequest? Item { get; set; }
}
