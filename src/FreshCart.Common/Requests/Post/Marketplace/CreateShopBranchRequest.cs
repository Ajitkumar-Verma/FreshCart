using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Marketplace;

/// <summary>Dedicated input contract for ShopBranchRequest.</summary>
public sealed class CreateShopBranchRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopBranchNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopBranchAddressLineMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string AddressLine { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopBranchCityMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceShopBranchPostalCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string PostalCode { get; set; } = string.Empty;

    [Range(typeof(decimal), ValidationLimits.MarketplaceShopBranchLatitudeMinimum, ValidationLimits.MarketplaceShopBranchLatitudeMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? Latitude { get; set; }

    [Range(typeof(decimal), ValidationLimits.MarketplaceShopBranchLongitudeMinimum, ValidationLimits.MarketplaceShopBranchLongitudeMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? Longitude { get; set; }

    public bool IsActive { get; set; } = true;
}
