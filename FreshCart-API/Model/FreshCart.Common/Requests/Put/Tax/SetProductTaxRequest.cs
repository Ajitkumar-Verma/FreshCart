using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Requests.Put.Tax;

/// <summary>Dedicated input contract for ProductTaxRequest.</summary>
public sealed class SetProductTaxRequest
{
    [Range(typeof(decimal), ValidationLimits.TaxProductTaxGstRateMinimum, ValidationLimits.TaxProductTaxGstRateMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? HsnCode { get; set; }
}
