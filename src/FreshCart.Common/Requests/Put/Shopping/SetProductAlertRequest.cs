using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for ProductAlertRequest.</summary>
public sealed class SetProductAlertRequest
{
    public bool StockAlert { get; set; }

    public bool PriceAlert { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal? TargetPrice { get; set; }
}
