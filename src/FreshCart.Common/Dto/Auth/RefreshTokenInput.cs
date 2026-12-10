using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Auth;
public sealed class RefreshTokenInput
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public string RefreshToken { get; set; } = string.Empty;
}
