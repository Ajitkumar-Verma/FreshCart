namespace FreshCart.Common.Dto.Inventory;

/// <summary>Application input for Inventory.Create.</summary>
public sealed class InventoryCreateInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid ProductVariantId { get; set; }
}
