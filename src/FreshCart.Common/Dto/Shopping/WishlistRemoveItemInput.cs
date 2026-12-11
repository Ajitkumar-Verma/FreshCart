namespace FreshCart.Common.Dto.Shopping;

/// <summary>Application input for Wishlists.RemoveItem.</summary>
public sealed class WishlistRemoveItemInput
{
    public Guid WishlistId { get; set; }

    public Guid ProductId { get; set; }
}
