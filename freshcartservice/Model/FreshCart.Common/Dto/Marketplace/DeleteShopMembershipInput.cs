namespace FreshCart.Common.Dto.Marketplace;

/// <summary>Application input for ShopMemberships.Delete.</summary>
public sealed class DeleteShopMembershipInput
{
    public Guid ShopId { get; set; }

    public Guid MembershipId { get; set; }
}
