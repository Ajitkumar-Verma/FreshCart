using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for VerifyEmailRequest.</summary>
public sealed class VerifyEmailRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.EmailAddress), MaxLength(ValidationLimits.AuthVerifyEmailEmailMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.AuthVerifyEmailTokenMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Token { get; set; } = string.Empty;
}
