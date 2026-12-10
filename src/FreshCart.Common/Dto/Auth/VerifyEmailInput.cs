using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class VerifyEmailInput
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(8000)]
    public string Token { get; set; } = string.Empty;
}
