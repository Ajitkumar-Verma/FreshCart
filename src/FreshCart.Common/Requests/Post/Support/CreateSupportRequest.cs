namespace FreshCart.Common.Requests.Post.Support;

/// <summary>Dedicated input contract for SupportCreateRequest.</summary>
public sealed class CreateSupportRequest
{
    public Guid? OrderItemId { get; set; }

    [System.ComponentModel.DataAnnotations.Range(ValidationLimits.SupportSupportCreateIssueTypeMinimum, ValidationLimits.SupportSupportCreateIssueTypeMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? IssueType { get; set; }

    [System.ComponentModel.DataAnnotations.Range(typeof(decimal), ValidationLimits.SupportSupportCreateAffectedQuantityMinimum, ValidationLimits.SupportSupportCreateAffectedQuantityMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range, ParseLimitsInInvariantCulture = true)]
    public decimal? AffectedQuantity { get; set; }

    public Guid? ShopOrderId { get; set; }

    [System.ComponentModel.DataAnnotations.Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), System.ComponentModel.DataAnnotations.StringLength(ValidationLimits.SupportSupportCreateSubjectMaximumLength, MinimumLength = ValidationLimits.SupportSupportCreateSubjectMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Subject { get; set; } = string.Empty;

    [System.ComponentModel.DataAnnotations.Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Required), System.ComponentModel.DataAnnotations.StringLength(ValidationLimits.SupportSupportCreateMessageMaximumLength, MinimumLength = ValidationLimits.SupportSupportCreateMessageMinimumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.StringLength)]
    public string Message { get; set; } = string.Empty;
}
