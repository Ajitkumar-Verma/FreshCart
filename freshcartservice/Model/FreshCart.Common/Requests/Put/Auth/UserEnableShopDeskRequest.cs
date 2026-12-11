namespace FreshCart.Common.Requests.Put.Auth;

/// <summary>Route values accepted by Users.EnableShopDesk.</summary>
public sealed class UserEnableShopDeskRequest
{
    public Guid UserId { get; set; }
}
