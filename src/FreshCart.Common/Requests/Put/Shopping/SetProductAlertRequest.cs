using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for ProductAlertRequest.</summary>
public sealed class SetProductAlertRequest
{
    public bool StockAlert { get; set; }

    public bool PriceAlert { get; set; }

    [Range(typeof(decimal), ValidationLimits.ShoppingProductAlertTargetPriceMinimum, ValidationLimits.ShoppingProductAlertTargetPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? TargetPrice { get; set; }
}
