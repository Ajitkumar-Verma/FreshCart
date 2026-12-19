namespace FreshCart.Common.Requests.Post.Inventory;

/// <summary>Route values accepted by Inventory.Create.</summary>
public sealed class InventoryCreateRequest
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid ProductVariantId { get; set; }
}
