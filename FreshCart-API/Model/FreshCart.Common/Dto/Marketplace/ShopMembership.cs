namespace FreshCart.Common.Dto.Marketplace;

/// <summary>Dedicated dto contract for ShopMembership.</summary>
public sealed class ShopMembership
{
    public Guid Id { get; set; }

    public Guid ShopId { get; set; }

    public string ApplicationRoles { get; set; } = string.Empty;

    public bool CanUseShopDesk { get; set; }

    public Guid UserId { get; set; }

    public string UserDisplayName { get; set; } = string.Empty;

    public string UserEmail { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
