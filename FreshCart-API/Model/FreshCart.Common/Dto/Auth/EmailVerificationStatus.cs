namespace FreshCart.Common.Dto.Auth;

/// <summary>Dedicated dto contract for EmailVerificationStatus.</summary>
public sealed class EmailVerificationStatus
{
    public string Email { get; set; } = string.Empty;

    public bool Verified { get; set; }

    public bool CanSend { get; set; }
}
