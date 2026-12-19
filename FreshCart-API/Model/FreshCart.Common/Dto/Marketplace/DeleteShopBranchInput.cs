namespace FreshCart.Common.Dto.Marketplace;

/// <summary>Application input for ShopBranches.Delete.</summary>
public sealed class DeleteShopBranchInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }
}
