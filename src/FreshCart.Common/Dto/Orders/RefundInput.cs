using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class RefundInput
{
    [Range(typeof(decimal), ValidationLimits.OrdersRefundAmountMinimum, ValidationLimits.OrdersRefundAmountMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRefundReasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Reason { get; set; } = string.Empty;
}
