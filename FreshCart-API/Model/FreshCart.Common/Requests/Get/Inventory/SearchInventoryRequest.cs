using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Inventory;

/// <summary>Query string of the shop inventory page: page, pageSize, query, sort (product, branch, onHand, reorderLevel, status), direction (asc, desc) and the low-stock filter.</summary>
public sealed class SearchInventoryRequest : SortablePageRequest
{
    public bool LowStockOnly { get; set; }
}
