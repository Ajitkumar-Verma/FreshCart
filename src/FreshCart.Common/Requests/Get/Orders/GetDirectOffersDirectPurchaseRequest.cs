using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Dedicated input contract for DirectPurchaseRequest.</summary>
public sealed class GetDirectOffersDirectPurchaseRequest
{
    [Required(ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Required)]
    public Guid ProductVariantId { get; set; }

    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal Quantity { get; set; } = 1;
}
