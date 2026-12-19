namespace FreshCart.Common.Requests.Delete.Marketplace;

/// <summary>Route values accepted by ShopBranches.Delete.</summary>
public sealed class DeleteShopBranchRequest
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }
}
