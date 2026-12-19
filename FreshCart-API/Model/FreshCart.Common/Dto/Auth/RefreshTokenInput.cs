using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class RefreshTokenInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public string RefreshToken { get; set; } = string.Empty;
}
