using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for RefundRequest.</summary>
public sealed class CreateRefundRequest
{
    [Range(typeof(decimal), ValidationLimits.OrdersRefundAmountMinimum, ValidationLimits.OrdersRefundAmountMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRefundReasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Reason { get; set; } = string.Empty;
}
