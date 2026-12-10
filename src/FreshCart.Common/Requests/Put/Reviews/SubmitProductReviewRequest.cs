using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Reviews;

/// <summary>Dedicated input contract for ProductReviewRequest.</summary>
public sealed class SubmitProductReviewRequest
{
    [Range(1, 5, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public byte Rating { get; set; }

    [MaxLength(1000, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.MaxLength)]
    public string? Comment { get; set; }
}
