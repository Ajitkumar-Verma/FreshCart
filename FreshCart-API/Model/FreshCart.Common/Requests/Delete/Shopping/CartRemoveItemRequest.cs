namespace FreshCart.Common.Requests.Delete.Shopping;

/// <summary>Route values accepted by Cart.RemoveItem.</summary>
public sealed class CartRemoveItemRequest
{
    public Guid ProductVariantId { get; set; }
}
