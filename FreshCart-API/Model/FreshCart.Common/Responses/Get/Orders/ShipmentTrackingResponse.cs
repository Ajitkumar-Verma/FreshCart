using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ShipmentTracking.</summary>
public sealed class ShipmentTrackingResponse
{
    [MaxLength(ValidationLimits.OrdersShipmentTrackingCarrierNameMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? CarrierName { get; set; }

    [MaxLength(ValidationLimits.OrdersShipmentTrackingTrackingReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? TrackingReference { get; set; }

    [MaxLength(ValidationLimits.OrdersShipmentTrackingTrackingUrlMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? TrackingUrl { get; set; }

    [MaxLength(ValidationLimits.OrdersShipmentTrackingDeliveryExceptionMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? DeliveryException { get; set; }

    [MaxLength(ValidationLimits.OrdersShipmentTrackingDeliveryConfirmationMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? DeliveryConfirmation { get; set; }

    public Guid ShopOrderId { get; set; }

    public DateTime? UpdatedOn { get; set; }
}
