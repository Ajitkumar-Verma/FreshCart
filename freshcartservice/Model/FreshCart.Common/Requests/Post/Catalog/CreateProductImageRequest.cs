using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Catalog;

/// <summary>Dedicated input contract for ProductImageRequest.</summary>
public sealed class CreateProductImageRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), Url(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Url), MaxLength(ValidationLimits.CatalogProductImageImageUrlMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string ImageUrl { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.CatalogProductImageAltTextMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? AltText { get; set; }

    [Range(ValidationLimits.CatalogProductImageSortOrderMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int SortOrder { get; set; }
}
