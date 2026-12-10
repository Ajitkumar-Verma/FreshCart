using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;
public sealed class VerifyEmailRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(8000)]
    public string Token { get; set; } = string.Empty;
}
