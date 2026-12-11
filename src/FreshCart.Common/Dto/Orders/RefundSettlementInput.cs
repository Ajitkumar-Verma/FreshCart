using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Orders;
public sealed class RefundSettlementInput
{
    [Range(RefundStatuses.Completed, RefundStatuses.Rejected, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [MaxLength(ValidationLimits.OrdersRefundSettlementGatewayReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? GatewayReference { get; set; }
}
