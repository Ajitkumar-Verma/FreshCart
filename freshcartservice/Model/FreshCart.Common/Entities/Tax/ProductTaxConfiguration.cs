using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Entities.Tax;
public class ProductTaxConfiguration
{
    [Range(typeof(decimal), ValidationLimits.TaxProductTaxGstRateMinimum, ValidationLimits.TaxProductTaxGstRateMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? HsnCode { get; set; }
}
