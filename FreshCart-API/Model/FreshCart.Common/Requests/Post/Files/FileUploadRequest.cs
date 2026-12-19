namespace FreshCart.Common.Requests.Post.Files;

/// <summary>A file sent inside a JSON body: name, media type and Base64 content, instead of a multipart upload.</summary>
public sealed class FileUploadRequest
{
    /// <summary>Name the browser reports for the file.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesFileNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string FileName { get; set; } = string.Empty;

    /// <summary>Media type of the file, for example <c>image/png</c>.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesContentTypeMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string ContentType { get; set; } = string.Empty;

    /// <summary>The file bytes as standard Base64 text.</summary>
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.FilesContentBase64MaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength), Base64Content(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Base64)]
    public string ContentBase64 { get; set; } = string.Empty;
}
