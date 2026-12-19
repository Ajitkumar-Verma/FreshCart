namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for DeliverySlotAvailability.</summary>
public sealed class DeliverySlotAvailabilityResponse
{
    public Guid Id { get; set; }

    public Guid ShopBranchId { get; set; }

    public DateOnly DeliveryDate { get; set; }

    public TimeSpan StartsAt { get; set; }

    public TimeSpan EndsAt { get; set; }

    public int Capacity { get; set; }

    public int ReservedCount { get; set; }

    public int AvailableCapacity => Math.Max(0, Capacity - ReservedCount);
}
