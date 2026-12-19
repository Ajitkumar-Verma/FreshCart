using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for ShopRequest.</summary>
public sealed class CreateShopRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), RegularExpression(ValidationPatterns.MarketplaceShopSlugPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression), MaxLength(ValidationLimits.MarketplaceShopSlugMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.MarketplaceShopDescriptionMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Description { get; set; }
}
