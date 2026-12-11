using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Reviews;

/// <summary>Dedicated input contract for ProductReviewRequest.</summary>
public sealed class SubmitReviewRequest
{
    [Range(ValidationLimits.ReviewsProductReviewRatingMinimum, ValidationLimits.ReviewsProductReviewRatingMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Rating { get; set; }

    [MaxLength(ValidationLimits.ReviewsProductReviewCommentMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Comment { get; set; }
}
