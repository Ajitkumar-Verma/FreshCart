using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;
public sealed class ProposeSubstitutionRequest
{
    [Range(typeof(decimal), ValidationLimits.OrdersSubstitutionProposalQuantityMinimum, ValidationLimits.OrdersSubstitutionProposalQuantityMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? Quantity { get; set; }

    public Guid OrderItemId { get; set; }

    public Guid ProductVariantId { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersSubstitutionProposalReasonMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Reason { get; set; } = string.Empty;
}
