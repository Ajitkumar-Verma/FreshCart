using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Orders;

public sealed class DirectPurchaseRequest
{
    [Required]
    public Guid ProductVariantId { get; set; }

    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText)]
    public decimal Quantity { get; set; } = 1;
}
