namespace FreshCart.Common.Requests.Delete.Marketplace;

/// <summary>Route values accepted by ShopMemberships.Delete.</summary>
public sealed class DeleteShopMembershipRequest
{
    public Guid ShopId { get; set; }

    public Guid MembershipId { get; set; }
}
