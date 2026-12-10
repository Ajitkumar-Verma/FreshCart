using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for WishlistRequest.</summary>
public sealed class UpdateWishlistRequest
{
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
}
