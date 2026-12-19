namespace FreshCart.Common.Requests.Post.Catalog;

/// <summary>A product image sent inside a JSON body: the file as Base64 content plus its gallery details.</summary>
public sealed class ProductImageUploadRequest
{
    /// <summary>Name the browser reports for the file.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesFileNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string FileName { get; set; } = string.Empty;

    /// <summary>Media type of the image: PNG, JPEG, GIF or WebP.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesContentTypeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string ContentType { get; set; } = string.Empty;

    /// <summary>The image bytes as standard Base64 text, up to 5 MiB once decoded.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesContentBase64MaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength), Base64Content(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Base64)]
    public string ContentBase64 { get; set; } = string.Empty;

    /// <summary>Optional accessible description of the image.</summary>
    [MaxLength(ValidationLimits.CatalogProductImageAltTextMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? AltText { get; set; }

    /// <summary>Non-negative position within the product gallery.</summary>
    [Range(ValidationLimits.CatalogProductImageSortOrderMinimum, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int SortOrder { get; set; }
}
