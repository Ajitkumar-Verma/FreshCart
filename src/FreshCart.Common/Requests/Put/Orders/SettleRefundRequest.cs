using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Orders;

/// <summary>Dedicated input contract for RefundSettlementRequest.</summary>
public sealed class SettleRefundRequest
{
    [Range(RefundStatuses.Completed, RefundStatuses.Rejected, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [MaxLength(ValidationLimits.OrdersRefundSettlementGatewayReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? GatewayReference { get; set; }
}
