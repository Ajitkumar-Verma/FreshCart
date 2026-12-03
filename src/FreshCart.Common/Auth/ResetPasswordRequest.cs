using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;

public sealed record ResetPasswordRequest(
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(4096)] string Token,
    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)] string NewPassword);
