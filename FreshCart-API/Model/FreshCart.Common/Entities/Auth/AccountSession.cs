namespace FreshCart.Common.Entities.Auth;
public sealed class AccountSession
{
    public Guid Id { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime LastRenewedOn { get; set; }

    public DateTime ExpiresAt { get; set; }

    public bool IsCurrent { get; set; }
}
