namespace FreshCart.Common.Dto.Support;
public sealed class SupportMessageInput
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), System.ComponentModel.DataAnnotations.StringLength(ValidationLimits.SupportSupportMessageBodyMaximumLength, MinimumLength = ValidationLimits.SupportSupportMessageBodyMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Body { get; set; } = string.Empty;
}
