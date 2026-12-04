using System.ComponentModel.DataAnnotations;

namespace FreshCart.Api.Requests;

/// <summary>HTTP multipart binding model; shared business contracts contain no ASP.NET file types.</summary>
public sealed class SupportAttachmentUpload
{
    [Required]
    public IFormFile File { get; set; } = null!;
}
