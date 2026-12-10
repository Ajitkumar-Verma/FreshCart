using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Shopping;

public sealed class ProductAlertRequest
{
    public bool StockAlert { get; set; }
    public bool PriceAlert { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? TargetPrice { get; set; }
}
