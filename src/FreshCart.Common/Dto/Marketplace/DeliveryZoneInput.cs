using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Marketplace;
public sealed class DeliveryZoneInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceDeliveryZoneNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.MarketplaceDeliveryZonePostalCodeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string PostalCode { get; set; } = string.Empty;

    [Range(typeof(decimal), ValidationLimits.MarketplaceDeliveryZoneDeliveryFeeMinimum, ValidationLimits.MarketplaceDeliveryZoneDeliveryFeeMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal DeliveryFee { get; set; }

    [Range(typeof(decimal), ValidationLimits.MarketplaceDeliveryZoneMinimumOrderMinimum, ValidationLimits.MarketplaceDeliveryZoneMinimumOrderMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal MinimumOrder { get; set; }

    public bool IsActive { get; set; } = true;
}
