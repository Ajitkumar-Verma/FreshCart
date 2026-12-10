using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class ChangePasswordInput
{
    [Required, MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string NewPassword { get; set; } = string.Empty;
}
