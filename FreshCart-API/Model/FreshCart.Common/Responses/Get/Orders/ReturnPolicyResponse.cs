using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for ReturnPolicy.</summary>
public sealed class ReturnPolicyResponse
{
    public bool CanEdit { get; set; }

    public Guid ShopId { get; set; }

    public bool Enabled { get; set; }

    [Range(ValidationLimits.OrdersReturnPolicyWindowDaysMinimum, ValidationLimits.OrdersReturnPolicyWindowDaysMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int WindowDays { get; set; }

    [MaxLength(ValidationLimits.OrdersReturnPolicyInstructionsMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Instructions { get; set; } = string.Empty;

    [MaxLength(ValidationLimits.OrdersReturnPolicyRulesMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string Rules { get; set; } = string.Empty;

    public IReadOnlyList<Guid> ProductIds { get; set; } = Array.Empty<Guid>();
}
