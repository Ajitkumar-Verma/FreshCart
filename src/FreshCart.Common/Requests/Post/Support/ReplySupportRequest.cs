namespace FreshCart.Common.Requests.Post.Support;

/// <summary>Dedicated input contract for SupportMessageRequest.</summary>
public sealed class ReplySupportRequest
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), System.ComponentModel.DataAnnotations.StringLength(ValidationLimits.SupportSupportMessageBodyMaximumLength, MinimumLength = ValidationLimits.SupportSupportMessageBodyMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Body { get; set; } = string.Empty;
}
