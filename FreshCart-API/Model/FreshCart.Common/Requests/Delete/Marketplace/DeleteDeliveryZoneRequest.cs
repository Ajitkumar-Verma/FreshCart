namespace FreshCart.Common.Requests.Delete.Marketplace;

/// <summary>Route values accepted by DeliveryConfiguration.DeleteZone.</summary>
public sealed class DeleteDeliveryZoneRequest
{
    public Guid ShopId { get; set; }

    public Guid BranchId { get; set; }

    public Guid ZoneId { get; set; }
}
