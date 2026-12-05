using System.ComponentModel.DataAnnotations;

namespace FreshCart.Api.Requests;

public sealed class ProfilePictureUpload
{
    [Required]
    public IFormFile File { get; set; } = null!;
}
