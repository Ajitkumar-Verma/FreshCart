using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Validation;

namespace FreshCart.Common.Requests.Put.Auth;

/// <summary>Dedicated input contract for UpdateManagedUserRequest.</summary>
public sealed class UpdateUpdateManagedUserRequest
{
    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(160)]
    public string DisplayName { get; set; } = string.Empty;

    [OptionalPhone, MaxLength(30)]
    public string? PhoneNumber { get; set; }
}
