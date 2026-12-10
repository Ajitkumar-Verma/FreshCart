using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Auth;
public sealed class RefreshTokenRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public string RefreshToken { get; set; } = string.Empty;
}
