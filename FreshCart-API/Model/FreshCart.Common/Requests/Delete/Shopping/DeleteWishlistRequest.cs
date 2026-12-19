namespace FreshCart.Common.Requests.Delete.Shopping;

/// <summary>Route values accepted by Wishlists.Delete.</summary>
public sealed class DeleteWishlistRequest
{
    public Guid WishlistId { get; set; }
}
