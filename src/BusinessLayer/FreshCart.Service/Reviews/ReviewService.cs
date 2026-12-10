using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reviews;
using FreshCart.IService.Reviews;

namespace FreshCart.Service.Reviews;
public sealed class ReviewService(IReviewRepository reviews, IUnitOfWork unitOfWork) : IReviewService
{
    public async Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await reviews.GetByProductAsync(productId, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview> SubmitAsync(Guid productId, Guid orderItemId, DTOs.Reviews.ProductReviewInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (request.Rating is < 1 or > 5)
            throw new ValidationAppException();
        if (!await reviews.CanReviewOrderItemAsync(actorUserId, productId, orderItemId, cancellationToken))
            throw new ForbiddenAppException();
        var existing = await reviews.GetByOrderItemAsync(actorUserId, orderItemId, cancellationToken);
        if (existing is not null)
        {
            existing.Rating = request.Rating;
            existing.Comment = request.Comment?.Trim();

            return await reviews.UpdateAsync(existing, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        }

        return await reviews.CreateAsync(new Entities.Reviews.ProductReview { Id = unitOfWork.CreatePrimaryKey(), ProductId = productId, UserId = actorUserId, OrderItemId = orderItemId, Rating = request.Rating, Comment = request.Comment?.Trim(), IsPublished = true }, actorUserId, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport> ReportAsync(Guid productId, Guid reviewId, DTOs.Reviews.ReviewReportInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < ReviewReportLimits.MinimumReasonLength || request.Reason.Trim().Length > ReviewReportLimits.MaximumReasonLength)
            throw new ValidationAppException();
        var review = await reviews.GetByIdAsync(reviewId, cancellationToken) ?? throw new NotFoundAppException();
        if (review.ProductId != productId)
            throw new NotFoundAppException();
        if (review.UserId == actorUserId)
            throw new ConflictAppException(AppErrorCodes.CannotReportOwnReview);
        if (await reviews.ReportExistsAsync(reviewId, actorUserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.ReviewAlreadyReported);

        return await reviews.CreateReportAsync(new Entities.Reviews.ProductReviewReport { Id = unitOfWork.CreatePrimaryKey(), ReviewId = reviewId, ReporterUserId = actorUserId, Reason = request.Reason.Trim(), Status = ReviewReportStatuses.Pending }, actorUserId, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default)
    {
        return reviews.GetPendingReportsAsync(cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport> ResolveReportAsync(Guid reportId, DTOs.Reviews.ReviewReportResolutionInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (request.Status is not ReviewReportStatuses.Resolved and not ReviewReportStatuses.Dismissed || request.Resolution?.Length > ReviewReportLimits.MaximumResolutionLength)
            throw new ValidationAppException();

        return await reviews.ResolveReportAsync(reportId, request.Status, request.Resolution?.Trim(), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Reviews.ProductReview> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await reviews.SetPublishedAsync(reviewId, isPublished, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteMineAsync(Guid reviewId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (!await reviews.SoftDeleteAsync(reviewId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }
}
