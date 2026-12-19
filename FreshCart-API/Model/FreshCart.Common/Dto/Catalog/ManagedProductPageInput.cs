using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Catalog;
public sealed class ManagedProductPageInput : SortablePageRequest
{
    public Guid? ShopId { get; set; }
}
