namespace FreshCart.Common.Dto.Auth;

/// <summary>What the access token needs from an account. It never carries the password hash.</summary>
public sealed class TokenSubject
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Written into the token so a security-stamp change invalidates it; not a credential.</summary>
    public string? SecurityStamp { get; set; }
}
