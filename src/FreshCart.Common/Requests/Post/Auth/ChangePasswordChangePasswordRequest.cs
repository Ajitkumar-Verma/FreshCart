using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for ChangePasswordRequest.</summary>
public sealed class ChangePasswordChangePasswordRequest
{
    [Required, MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string NewPassword { get; set; } = string.Empty;
}
