namespace FreshCart.Common.Entities.Auth;

/// <summary>Persisted role assignment state used by the account assignment workflow.</summary>
public sealed class UserRoleState
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid RoleId { get; set; }

    public bool IsDeleted { get; set; }
}
