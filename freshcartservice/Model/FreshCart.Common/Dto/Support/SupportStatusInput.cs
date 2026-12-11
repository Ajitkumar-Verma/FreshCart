namespace FreshCart.Common.Dto.Support;
public sealed class SupportStatusInput
{
    [System.ComponentModel.DataAnnotations.Range(ValidationLimits.SupportSupportStatusStatusMinimum, ValidationLimits.SupportSupportStatusStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }
}
