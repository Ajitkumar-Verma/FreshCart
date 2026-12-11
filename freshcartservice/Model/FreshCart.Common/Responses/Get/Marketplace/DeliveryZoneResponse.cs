namespace FreshCart.Common.Responses.Get.Marketplace;

/// <summary>Dedicated response contract for DeliveryZone.</summary>
public sealed class DeliveryZoneResponse
{
    public Guid Id { get; set; }

    public Guid ShopBranchId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public decimal DeliveryFee { get; set; }

    public decimal MinimumOrder { get; set; }

    public bool IsActive { get; set; }
}
