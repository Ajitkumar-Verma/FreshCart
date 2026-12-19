using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Inventory;
public sealed class InventoryPageInput : SortablePageRequest
{
    public bool LowStockOnly { get; set; }
}
