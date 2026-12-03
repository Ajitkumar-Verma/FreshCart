using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
namespace FreshCart.Common.Tax;

public class BranchTaxRequest
{
    [RegularExpression(GstPolicy.GstinPattern)]
    public string? Gstin { get; set; }

    [Range(typeof(decimal), "0", "100")]
    public decimal DeliveryGstRate { get; set; }

    [RegularExpression(GstPolicy.SacPattern)]
    public string? DeliverySacCode { get; set; }

    public bool UseUtgst { get; set; }
}
