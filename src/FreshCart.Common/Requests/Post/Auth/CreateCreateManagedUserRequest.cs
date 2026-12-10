using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Validation;

namespace FreshCart.Common.Requests.Post.Auth;

/// <summary>Dedicated input contract for CreateManagedUserRequest.</summary>
public sealed class CreateCreateManagedUserRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(AuthPolicy.MinimumPasswordLength), MaxLength(AuthPolicy.MaximumPasswordLength)]
    public string Password { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;

    [OptionalPhone, MaxLength(30)]
    public string? PhoneNumber { get; set; }

    [MaxLength(256, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? RoleName { get; set; }
}
