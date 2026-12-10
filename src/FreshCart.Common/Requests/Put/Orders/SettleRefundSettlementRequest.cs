using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Orders;

/// <summary>Dedicated input contract for RefundSettlementRequest.</summary>
public sealed class SettleRefundSettlementRequest
{
    [Range(RefundStatuses.Completed, RefundStatuses.Rejected, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Status { get; set; }

    [MaxLength(200, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? GatewayReference { get; set; }
}
