namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for DeliverySlot.</summary>
public sealed class DeliverySlotResponse
{
    public Guid Id { get; set; }

    public Guid ShopBranchId { get; set; }

    public TimeSpan StartsAt { get; set; }

    public TimeSpan EndsAt { get; set; }

    public int Capacity { get; set; }

    public bool IsActive { get; set; }
}
