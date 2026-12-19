using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Catalog;
public sealed class CategoryInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.CatalogCategoryNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), RegularExpression(ValidationPatterns.CatalogCategorySlugPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression), MaxLength(ValidationLimits.CatalogCategorySlugMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Slug { get; set; } = string.Empty;

    public Guid? ParentCategoryId { get; set; }

    public bool IsActive { get; set; } = true;

    [Range(ValidationLimits.CatalogCategorySortOrderMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int SortOrder { get; set; }
}
