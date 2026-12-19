namespace FreshCart.Common.Requests.Delete.Auth;

/// <summary>Route values accepted by AccountSecurity.RevokeSession.</summary>
public sealed class AccountRevokeSessionRequest
{
    public Guid SessionId { get; set; }
}
