using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Shopping;
public sealed class ProductAlertInput
{
    public bool StockAlert { get; set; }

    public bool PriceAlert { get; set; }

    [Range(typeof(decimal), ValidationLimits.ShoppingProductAlertTargetPriceMinimum, ValidationLimits.ShoppingProductAlertTargetPriceMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? TargetPrice { get; set; }
}
