using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for RefreshTokenRequest.</summary>
public sealed class RefreshTokenRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public string RefreshToken { get; set; } = string.Empty;
}
