using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;

public sealed record ChangePasswordRequest(
    [Required, MaxLength(AuthPolicy.MaximumPasswordLength)] string CurrentPassword,
    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)] string NewPassword);
