using FreshCart.Common.Constants;
using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class DisputeResolutionInput
{
    [Range(DisputeStatuses.UnderReview, DisputeStatuses.Rejected, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }

    [StringLength(DisputeLimits.MaximumResolutionLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string? Resolution { get; set; }
}
