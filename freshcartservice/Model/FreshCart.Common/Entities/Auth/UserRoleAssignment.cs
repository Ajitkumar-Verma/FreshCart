namespace FreshCart.Common.Entities.Auth;
public sealed class UserRoleAssignment
{
    public Guid UserId { get; set; }

    public string RoleName { get; set; } = string.Empty;
}
