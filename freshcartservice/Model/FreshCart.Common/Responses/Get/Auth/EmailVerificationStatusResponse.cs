namespace FreshCart.Common.Responses.Get.Auth;

/// <summary>Dedicated response contract for EmailVerificationStatus.</summary>
public sealed class EmailVerificationStatusResponse
{
    public string Email { get; set; } = string.Empty;

    public bool Verified { get; set; }

    public bool CanSend { get; set; }
}
