using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;

public sealed class UpdateManagedUserRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? PhoneNumber { get; set; }
}
