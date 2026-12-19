using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Tax;

/// <summary>Dedicated dto contract for ProductTaxSettings.</summary>
public sealed class ProductTaxSettings
{
    [Range(typeof(decimal), ValidationLimits.TaxProductTaxGstRateMinimum, ValidationLimits.TaxProductTaxGstRateMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal GstRate { get; set; }

    [RegularExpression(GstPolicy.HsnPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? HsnCode { get; set; }

    public Guid ProductId { get; set; }

    public bool IsConfigured { get; set; }
}
