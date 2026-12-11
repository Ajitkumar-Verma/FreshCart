using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;

namespace FreshCart.Common.Dto.Tax;

/// <summary>Dedicated dto contract for BranchTaxSettings.</summary>
public sealed class BranchTaxSettings
{
    [RegularExpression(GstPolicy.GstinPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? Gstin { get; set; }

    [Range(typeof(decimal), ValidationLimits.TaxBranchTaxDeliveryGstRateMinimum, ValidationLimits.TaxBranchTaxDeliveryGstRateMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal DeliveryGstRate { get; set; }

    [RegularExpression(GstPolicy.SacPattern, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.RegularExpression)]
    public string? DeliverySacCode { get; set; }

    public bool UseUtgst { get; set; }

    public Guid BranchId { get; set; }

    public bool IsConfigured { get; set; }
}
