using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class CashPaymentConfirmationInput
{
    [Required, MaxLength(200)]
    public string ReceiptReference { get; set; } = string.Empty;
}
