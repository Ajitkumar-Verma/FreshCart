using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;

public class ShipmentTrackingRequest
{
    [MaxLength(120)]
    public string? CarrierName { get; set; }

    [MaxLength(160)]
    public string? TrackingReference { get; set; }

    [MaxLength(1500)]
    public string? TrackingUrl { get; set; }

    [MaxLength(1000)]
    public string? DeliveryException { get; set; }

    [MaxLength(250)]
    public string? DeliveryConfirmation { get; set; }
}
