using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Reviews;
/// <summary>Product reviews, review reports and moderation.</summary>
public interface IReviewService
{
    /// <summary>Lists published reviews for a product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Reviews.ProductReview>> GetByProductAsync(Guid productId);

    /// <summary>Creates or updates the authenticated customer's review for a purchased order item.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reviews.ProductReview> SubmitAsync(Guid productId, Guid orderItemId, DTOs.Reviews.ProductReviewInput request, Guid actorUserId);

    /// <summary>Reports a published review for platform moderation.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reviews.ProductReviewReport> ReportAsync(Guid productId, Guid reviewId, DTOs.Reviews.ReviewReportInput request, Guid actorUserId);

    /// <summary>Lists review reports awaiting platform moderation.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Reviews.ProductReviewReport>> GetPendingReportsAsync();

    /// <summary>Resolves a pending report as a platform administrator.</summary>
    /// <param name="reportId">Report Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reviews.ProductReviewReport> ResolveReportAsync(Guid reportId, DTOs.Reviews.ReviewReportResolutionInput request, Guid actorUserId);

    /// <summary>Changes review visibility as a platform administrator.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="isPublished">Is Published.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reviews.ProductReview> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId);

    /// <summary>Soft-deletes an owned review.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteMineAsync(Guid reviewId, Guid actorUserId);
}
