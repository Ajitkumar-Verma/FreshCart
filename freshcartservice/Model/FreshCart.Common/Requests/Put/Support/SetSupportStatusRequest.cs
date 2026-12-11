namespace FreshCart.Common.Requests.Put.Support;

/// <summary>Dedicated input contract for SupportStatusRequest.</summary>
public sealed class SetSupportStatusRequest
{
    [System.ComponentModel.DataAnnotations.Range(ValidationLimits.SupportSupportStatusStatusMinimum, ValidationLimits.SupportSupportStatusStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Status { get; set; }
}
