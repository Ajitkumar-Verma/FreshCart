namespace FreshCart.Common.Dto.Marketplace;

/// <summary>Application input for DeliveryConfiguration.DeleteZone.</summary>
public sealed class DeleteDeliveryZoneInput
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid ZoneId { get; set; }
}
