using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Reviews;
public sealed class ProductReviewInput
{
    [Range(ValidationLimits.ReviewsProductReviewRatingMinimum, ValidationLimits.ReviewsProductReviewRatingMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte Rating { get; set; }

    [MaxLength(ValidationLimits.ReviewsProductReviewCommentMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Comment { get; set; }
}
