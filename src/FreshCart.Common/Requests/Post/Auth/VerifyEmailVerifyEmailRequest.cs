using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for VerifyEmailRequest.</summary>
public sealed class VerifyEmailVerifyEmailRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(8000)]
    public string Token { get; set; } = string.Empty;
}
