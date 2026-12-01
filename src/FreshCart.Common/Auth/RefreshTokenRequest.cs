using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;

public sealed class RefreshTokenRequest
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}
