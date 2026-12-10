using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for WishlistRequest.</summary>
public sealed class CreateWishlistRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
