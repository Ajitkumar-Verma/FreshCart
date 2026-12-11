namespace FreshCart.Common.Requests.Delete.Auth;

/// <summary>Route values accepted by Users.Delete.</summary>
public sealed class DeleteUserRequest
{
    public Guid UserId { get; set; }
}
