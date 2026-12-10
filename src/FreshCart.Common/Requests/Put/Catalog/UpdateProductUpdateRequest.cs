using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Catalog;

/// <summary>Dedicated input contract for ProductUpdateRequest.</summary>
public sealed class UpdateProductUpdateRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid CategoryId { get; set; }

    [Required, MaxLength(180)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(2000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Description { get; set; }

    [MaxLength(120, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Origin { get; set; }

    [MaxLength(80, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Season { get; set; }

    [MaxLength(80, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Grade { get; set; }

    public DateTime? PackedOn { get; set; }

    [MaxLength(500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? StorageInstructions { get; set; }

    [MaxLength(120, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CertificationName { get; set; }

    [MaxLength(160, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CertificationReference { get; set; }

    public bool IsActive { get; set; } = true;
}
