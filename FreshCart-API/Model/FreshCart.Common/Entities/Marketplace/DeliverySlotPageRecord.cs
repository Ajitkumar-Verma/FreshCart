using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Marketplace;
public sealed class DeliverySlotPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public Guid ShopBranchId { get; set; }

    public TimeSpan StartsAt { get; set; }

    public TimeSpan EndsAt { get; set; }

    public int Capacity { get; set; }

    public bool IsActive { get; set; }
}
