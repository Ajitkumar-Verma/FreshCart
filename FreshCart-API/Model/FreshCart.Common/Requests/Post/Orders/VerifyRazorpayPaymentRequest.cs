using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for RazorpayVerificationRequest.</summary>
public sealed class VerifyRazorpayPaymentRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRazorpayVerificationRazorpayOrderIdMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRazorpayVerificationRazorpayPaymentIdMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), MaxLength(ValidationLimits.OrdersRazorpayVerificationRazorpaySignatureMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string RazorpaySignature { get; set; } = string.Empty;
}
