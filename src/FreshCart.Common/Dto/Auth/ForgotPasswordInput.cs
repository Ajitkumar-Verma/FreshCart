using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class ForgotPasswordInput
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}
