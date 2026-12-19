namespace FreshCart.Common.Entities.Auth;
public sealed class UserAccount
{
    public Guid EmailVerificationVersion { get; set; }

    public bool EmailConfirmed { get; set; }

    public Guid Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string NormalizedEmail { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string NormalizedUserName { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string? PhoneNumber { get; set; }

    public string? SecurityStamp { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
}
