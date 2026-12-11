using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Responses.Get.Tax;

/// <summary>Dedicated response contract for ProductTaxSettings.</summary>
public sealed class ProductTaxSettingsResponse
{
    [Range(typeof(decimal), ValidationLimits.TaxProductTaxSettingsGstRateMinimum, ValidationLimits.TaxProductTaxSettingsGstRateMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? HsnCode { get; set; }

    public Guid ProductId { get; set; }

    public bool IsConfigured { get; set; }
}
