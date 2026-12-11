namespace FreshCart.Common.Responses.Get.Auth;

/// <summary>Dedicated response contract for AccountSession.</summary>
public sealed class AccountSessionResponse
{
    public Guid Id { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime LastRenewedOn { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsCurrent { get; set; }
}
