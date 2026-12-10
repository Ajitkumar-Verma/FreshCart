using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for RazorpayVerificationRequest.</summary>
public sealed class VerifyRazorpayPaymentRazorpayVerificationRequest
{
    [Required, MaxLength(80)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string RazorpaySignature { get; set; } = string.Empty;
}
