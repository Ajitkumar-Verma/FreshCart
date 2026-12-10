using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Validation;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for RegisterRequest.</summary>
public sealed class RegisterRegisterRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;

    [OptionalPhone, MaxLength(30)]
    public string? PhoneNumber { get; set; }
}
