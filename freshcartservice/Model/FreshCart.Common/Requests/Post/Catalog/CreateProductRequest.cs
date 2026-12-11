using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Catalog;

/// <summary>Dedicated input contract for ProductCreateRequest.</summary>
public sealed class CreateProductRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid ShopId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid CategoryId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductCreateNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.CatalogProductCreateDescriptionMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Description { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateOriginMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Origin { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateSeasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Season { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateGradeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateStorageInstructionsMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? StorageInstructions { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateCertificationNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CertificationName { get; set; }

    [MaxLength(ValidationLimits.CatalogProductCreateCertificationReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CertificationReference { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductCreateSKUMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string SKU { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductCreateUnitNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string UnitName { get; set; } = string.Empty;

    [Range(typeof(decimal), ValidationLimits.CatalogProductCreateUnitQuantityMinimum, ValidationLimits.CatalogProductCreateUnitQuantityMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal UnitQuantity { get; set; }

    [Range(typeof(decimal), ValidationLimits.CatalogProductCreateUnitPriceMinimum, ValidationLimits.CatalogProductCreateUnitPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), StringLength(ValidationLimits.CatalogProductCreateCurrencyCodeMaximumLength, MinimumLength = ValidationLimits.CatalogProductCreateCurrencyCodeMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string CurrencyCode { get; set; } = GstPolicy.CurrencyCode;
}
