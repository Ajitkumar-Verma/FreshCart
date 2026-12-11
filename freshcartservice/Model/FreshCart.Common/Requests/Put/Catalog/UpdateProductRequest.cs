using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Catalog;

/// <summary>Dedicated input contract for ProductUpdateRequest.</summary>
public sealed class UpdateProductRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid CategoryId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogProductUpdateNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.CatalogProductUpdateDescriptionMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Description { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateOriginMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Origin { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateSeasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Season { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateGradeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateStorageInstructionsMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? StorageInstructions { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateCertificationNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CertificationName { get; set; }

    [MaxLength(ValidationLimits.CatalogProductUpdateCertificationReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CertificationReference { get; set; }

    public bool IsActive { get; set; } = true;
}
