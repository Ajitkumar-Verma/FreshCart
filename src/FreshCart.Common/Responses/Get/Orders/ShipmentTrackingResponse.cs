using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ShipmentTracking.</summary>
public sealed class ShipmentTrackingResponse
{
    [MaxLength(120, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? CarrierName { get; set; }

    [MaxLength(160, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? TrackingReference { get; set; }

    [MaxLength(1500, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? TrackingUrl { get; set; }

    [MaxLength(1000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? DeliveryException { get; set; }

    [MaxLength(250, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? DeliveryConfirmation { get; set; }

    public Guid ShopOrderId { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
