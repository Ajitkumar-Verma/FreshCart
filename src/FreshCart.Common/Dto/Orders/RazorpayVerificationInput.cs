using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class RazorpayVerificationInput
{
    [Required, MaxLength(80)]
    public string RazorpayOrderId { get; set; } = string.Empty;

    [Required, MaxLength(80)]
    public string RazorpayPaymentId { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string RazorpaySignature { get; set; } = string.Empty;
}
