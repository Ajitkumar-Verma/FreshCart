using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Catalog;

/// <summary>Dedicated input contract for ProductVariantRequest.</summary>
public sealed class CreateProductVariantRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductVariantSKUMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string SKU { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductVariantUnitNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string UnitName { get; set; } = string.Empty;

    [Range(typeof(decimal), ValidationLimits.CatalogProductVariantUnitQuantityMinimum, ValidationLimits.CatalogProductVariantUnitQuantityMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal UnitQuantity { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductVariantUnitPriceMinimum, ValidationLimits.CatalogProductVariantUnitPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), StringLength(ValidationLimits.CatalogProductVariantCurrencyCodeMaximumLength, MinimumLength = ValidationLimits.CatalogProductVariantCurrencyCodeMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string CurrencyCode { get; set; } = GstPolicy.CurrencyCode;

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;
}
