using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Reviews;
public interface IReviewRepository
{
    /// <summary>Returns published, non-deleted reviews for a product.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Finds the review for a user and purchased order item.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview?> GetByOrderItemAsync(IUnitOfWork unitOfWork, Guid userId, Guid orderItemId);

    /// <summary>Finds an active review by its identifier.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reviews.ProductReview?> GetByIdAsync(IUnitOfWork unitOfWork, Guid reviewId);

    /// <summary>Checks whether this user already reported the review.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="reporterUserId">Reporter User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ReportExistsAsync(IUnitOfWork unitOfWork, Guid reviewId, Guid reporterUserId);

    /// <summary>Inserts one review report in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="report">Report.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateReportAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReviewReport report, Guid actorUserId);

    /// <summary>Reads pending, non-deleted review reports.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(IUnitOfWork unitOfWork);

    /// <summary>Updates a pending report and returns it when the transition succeeds.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reportId">Report Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ResolveReportAsync(IUnitOfWork unitOfWork, Guid reportId, byte status, string? resolution, Guid actorUserId);

    /// <summary>Validates ownership and product relationship for a completed purchased order item.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="orderItemId">Order Item Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanReviewOrderItemAsync(IUnitOfWork unitOfWork, Guid userId, Guid productId, Guid orderItemId);

    /// <summary>Creates one product review.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="review">Review.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId);

    /// <summary>Updates rating and comment on an existing review.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="review">Review.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId);

    /// <summary>Changes published state for an active review.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="isPublished">Is Published.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetPublishedAsync(IUnitOfWork unitOfWork, Guid reviewId, bool isPublished, Guid actorUserId);

    /// <summary>Soft-deletes an active review owned by one user.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reviewId">Review Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid reviewId, Guid userId);

    /// <summary>Reads ProductReviewReport through its dedicated lookup procedure.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="reportId">Identifier of the requested record.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Reviews.ProductReviewReport?> GetReportByIdAsync(IUnitOfWork unitOfWork, Guid reportId);
}
