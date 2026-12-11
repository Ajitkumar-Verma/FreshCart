using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Reviews;
public interface IReviewRepository
{
    /// <summary>Returns published, non-deleted reviews for a product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Finds the review for a user and purchased order item.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview?> GetByOrderItemAsync(Guid userId, Guid orderItemId, CancellationToken cancellationToken = default);

    /// <summary>Finds an active review by its identifier.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview?> GetByIdAsync(Guid reviewId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether this user already reported the review.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="reporterUserId">Reporter User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ReportExistsAsync(Guid reviewId, Guid reporterUserId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one review report in the current transaction.</summary>
    /// <param name="report">Report.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateReportAsync(Entities.Reviews.ProductReviewReport report, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads pending, non-deleted review reports.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates a pending report and returns it when the transition succeeds.</summary>
    /// <param name="reportId">Report Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ResolveReportAsync(Guid reportId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Validates ownership and product relationship for a completed purchased order item.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanReviewOrderItemAsync(Guid userId, Guid productId, Guid orderItemId, CancellationToken cancellationToken = default);

    /// <summary>Creates one product review.</summary>
    /// <param name="review">Review.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates rating and comment on an existing review.</summary>
    /// <param name="review">Review.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes published state for an active review.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="isPublished">Is Published.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes an active review owned by one user.</summary>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid reviewId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads ProductReviewReport through its dedicated lookup procedure.</summary>
    /// <param name="reportId">Identifier of the requested record.</param>
    /// <param name="cancellationToken">Cancels the database read.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Reviews.ProductReviewReport?> GetReportByIdAsync(Guid reportId, CancellationToken cancellationToken = default);
}
