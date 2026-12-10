using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Orders;

/// <summary>Dedicated input contract for CashPaymentConfirmationRequest.</summary>
public sealed class ConfirmCashPaymentCashPaymentConfirmationRequest
{
    [Required, MaxLength(200)]
    public string ReceiptReference { get; set; } = string.Empty;
}
