using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Support;
public sealed class QualityResolutionInput
{
    [Range(ValidationLimits.SupportQualityResolutionResolutionMinimum, ValidationLimits.SupportQualityResolutionResolutionMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Resolution { get; set; }

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), StringLength(ValidationLimits.SupportQualityResolutionNoteMaximumLength, MinimumLength = ValidationLimits.SupportQualityResolutionNoteMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Note { get; set; } = string.Empty;
}
