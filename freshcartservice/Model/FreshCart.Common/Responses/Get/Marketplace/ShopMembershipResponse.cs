namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for ShopMembership.</summary>
public sealed class ShopMembershipResponse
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
