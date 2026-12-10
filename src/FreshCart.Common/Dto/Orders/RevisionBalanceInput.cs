using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class RevisionBalanceInput
{
    [Required, MaxLength(200)]
    public string ReceiptReference { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Amount { get; set; }
}
