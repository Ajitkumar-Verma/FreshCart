using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for ForgotPasswordRequest.</summary>
public sealed class ForgotPasswordRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.EmailAddress), MaxLength(ValidationLimits.AuthForgotPasswordEmailMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Email { get; set; } = string.Empty;
}
