using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Validation;

namespace FreshCart.Common.Requests.Put.Auth;

/// <summary>Dedicated input contract for UserProfileRequest.</summary>
public sealed class UpdateProfileRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.EmailAddress), MaxLength(ValidationLimits.AuthUserProfileEmailMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.AuthUserProfileDisplayNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string DisplayName { get; set; } = string.Empty;

    [OptionalPhone, MaxLength(ValidationLimits.AuthUserProfilePhoneNumberMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? PhoneNumber { get; set; }
}
