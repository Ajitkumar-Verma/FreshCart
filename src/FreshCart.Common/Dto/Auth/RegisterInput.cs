using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Validation;

namespace FreshCart.Common.Dto.Auth;
public sealed class RegisterInput
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.EmailAddress), MaxLength(ValidationLimits.AuthRegisterEmailMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MinLength(AuthPolicy.MinimumPasswordLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MinLength), MaxLength(AuthPolicy.MaximumPasswordLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.AuthRegisterDisplayNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string DisplayName { get; set; } = string.Empty;

    [OptionalPhone, MaxLength(ValidationLimits.AuthRegisterPhoneNumberMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? PhoneNumber { get; set; }
}
