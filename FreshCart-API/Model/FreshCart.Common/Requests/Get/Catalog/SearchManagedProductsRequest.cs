using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Catalog;

/// <summary>Query string of the managed product page: page, pageSize, query, sort (name, shop, category, price, createdOn), direction (asc, desc) and the optional shop filter.</summary>
public sealed class SearchManagedProductsRequest : SortablePageRequest
{
    public Guid? ShopId { get; set; }
}
