using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
namespace FreshCart.Common.Tax;

public class ProductTaxRequest
{
    [Range(typeof(decimal), "0", "100")]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern)]
    public string? HsnCode { get; set; }
}
