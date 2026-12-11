namespace FreshCart.Common.Entities.Auth;
public sealed class EmailVerificationStatus
{
    public string Email { get; set; } = string.Empty;

    public bool Verified { get; set; }

    public bool CanSend { get; set; }
}
