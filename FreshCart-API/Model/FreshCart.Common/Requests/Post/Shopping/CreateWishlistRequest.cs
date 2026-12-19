using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for WishlistRequest.</summary>
public sealed class CreateWishlistRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.ShoppingWishlistNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;
}
