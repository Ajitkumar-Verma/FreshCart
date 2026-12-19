namespace FreshCart.Common.Dto.Auth;

/// <summary>Application input for AccountSecurity.RevokeSession.</summary>
public sealed class AccountRevokeSessionInput
{
    public Guid SessionId { get; set; }
}
