using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Marketplace;
public sealed class ManagedShopPageInput : SortablePageRequest
{
    public byte? Status { get; set; }
}
