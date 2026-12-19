namespace FreshCart.Common.Dto.Shopping;

/// <summary>Application input for Cart.RemoveItem.</summary>
public sealed class CartRemoveItemInput
{
    public Guid ProductVariantId { get; set; }
}
