namespace FreshCart.Common.Responses.Get.Reviews;

/// <summary>Number and average rating of the published reviews of a product.</summary>
public sealed class ProductReviewSummaryResponse
{
    public int ReviewCount { get; set; }

    public decimal AverageRating { get; set; }
}
