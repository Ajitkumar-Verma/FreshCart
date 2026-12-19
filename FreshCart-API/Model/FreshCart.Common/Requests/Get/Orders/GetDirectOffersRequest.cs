using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Get.Orders;

/// <summary>Dedicated input contract for DirectPurchaseRequest.</summary>
public sealed class GetDirectOffersRequest
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required)]
    public Guid ProductVariantId { get; set; }

    [Range(typeof(decimal), PurchaseLimits.MinimumQuantityText, PurchaseLimits.MaximumQuantityText, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal Quantity { get; set; } = ContractDefaults.InitialItemQuantity;
}
