using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Inventory;
public sealed class LowStockPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public Guid ShopBranchId { get; set; }

    public Guid ProductVariantId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string VariantName { get; set; } = string.Empty;

    public decimal QuantityOnHand { get; set; }

    public decimal ReorderLevel { get; set; }

    public bool IsLowStock { get; set; }
}
