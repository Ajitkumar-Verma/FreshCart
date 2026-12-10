using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for LoginRequest.</summary>
public sealed class LoginLoginRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string Password { get; set; } = string.Empty;
}
