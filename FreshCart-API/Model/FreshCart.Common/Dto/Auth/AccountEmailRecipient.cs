namespace FreshCart.Common.Dto.Auth;

/// <summary>Who an account email goes to and what it needs to decide on the message.</summary>
public sealed class AccountEmailRecipient
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }
}
