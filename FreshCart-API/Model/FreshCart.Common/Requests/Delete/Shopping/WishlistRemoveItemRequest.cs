namespace FreshCart.Common.Requests.Delete.Shopping;

/// <summary>Route values accepted by Wishlists.RemoveItem.</summary>
public sealed class WishlistRemoveItemRequest
{
    public Guid WishlistId { get; set; }

    public Guid ProductId { get; set; }
}
