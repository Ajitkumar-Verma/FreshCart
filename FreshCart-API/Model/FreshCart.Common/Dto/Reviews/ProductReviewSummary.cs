namespace FreshCart.Common.Dto.Reviews;

/// <summary>Number and average rating of the published reviews of a product.</summary>
public sealed class ProductReviewSummary
{
    public int ReviewCount { get; set; }

    public decimal AverageRating { get; set; }
}
