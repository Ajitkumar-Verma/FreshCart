namespace FreshCart.Common.Dto.Shopping;

/// <summary>Application input for Wishlists.AddItem.</summary>
public sealed class WishlistAddItemInput
{
    public Guid WishlistId { get; set; }

    public Guid ProductId { get; set; }
}
