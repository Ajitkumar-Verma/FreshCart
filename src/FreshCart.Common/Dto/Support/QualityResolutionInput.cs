using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Support;
public sealed class QualityResolutionInput
{
    [Range(1, 3, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Resolution { get; set; }

    [Required, StringLength(1000, MinimumLength = 5)]
    public string Note { get; set; } = string.Empty;
}
