using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Tax;

/// <summary>Dedicated input contract for BranchTaxRequest.</summary>
public sealed class SetBranchTaxRequest
{
    [RegularExpression(GstPolicy.GstinPattern, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.RegularExpression)]
    public string? Gstin { get; set; }

    [Range(typeof(decimal), "0", "100", ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public decimal DeliveryGstRate { get; set; }

    [RegularExpression(GstPolicy.SacPattern, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.RegularExpression)]
    public string? DeliverySacCode { get; set; }

    public bool UseUtgst { get; set; }
}
