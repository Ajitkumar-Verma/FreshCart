using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for RevisionBalanceRequest.</summary>
public sealed class ConfirmRevisionBalanceRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRevisionBalanceReceiptReferenceMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string ReceiptReference { get; set; } = string.Empty;

    [Range(typeof(decimal), ValidationLimits.OrdersRevisionBalanceAmountMinimum, ValidationLimits.OrdersRevisionBalanceAmountMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Amount { get; set; }
}
