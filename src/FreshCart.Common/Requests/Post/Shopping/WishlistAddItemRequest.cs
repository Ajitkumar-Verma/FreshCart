namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Route values accepted by Wishlists.AddItem.</summary>
public sealed class WishlistAddItemRequest
{
    public Guid WishlistId { get; set; }

    public Guid ProductId { get; set; }
}
