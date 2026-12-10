using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class CreateSuperUserInput
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;
}
