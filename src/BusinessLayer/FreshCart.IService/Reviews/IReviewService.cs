using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Reviews;
public interface IReviewService
{
    /// <summary>Lists published reviews for a product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Creates or updates the authenticated customer's review for a purchased order item.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview> SubmitAsync(Guid productId, Guid orderItemId, DTOs.Reviews.ProductReviewInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reports a published review for platform moderation.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReviewReport> ReportAsync(Guid productId, Guid reviewId, DTOs.Reviews.ReviewReportInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists review reports awaiting platform moderation.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default);

    /// <summary>Resolves a pending report as a platform administrator.</summary>
    /// <param name="reportId">Report Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReviewReport> ResolveReportAsync(Guid reportId, DTOs.Reviews.ReviewReportResolutionInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes review visibility as a platform administrator.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="isPublished">Is Published.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes an owned review.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteMineAsync(Guid reviewId, Guid actorUserId, CancellationToken cancellationToken = default);
}
