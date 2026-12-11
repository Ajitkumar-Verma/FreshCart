using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reviews;
using FreshCart.IService.Reviews;

namespace FreshCart.Service.Reviews;
public sealed class ReviewService(
    IReviewRepository reviews,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IReviewService
{
    public async Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await reviews.GetByProductAsync(productId, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview> SubmitAsync(Guid productId, Guid orderItemId, DTOs.Reviews.ProductReviewInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (request.Rating is < 1 or > 5)
            throw new ValidationAppException();
        if (!await reviews.CanReviewOrderItemAsync(actorUserId, productId, orderItemId, cancellationToken))
            throw new ForbiddenAppException();
        var existing = await reviews.GetByOrderItemAsync(actorUserId, orderItemId, cancellationToken);
        if (existing is not null)
        {
            existing.Rating = request.Rating;
            existing.Comment = request.Comment?.Trim();

            return await UpdateReviewAndReadAsync(existing, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
        }

        return await CreateReviewAndReadAsync(new Entities.Reviews.ProductReview
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            ProductId = productId,
            UserId = actorUserId,
            OrderItemId = orderItemId,
            Rating = request.Rating,
            Comment = request.Comment?.Trim(),
            IsPublished = true
        }, actorUserId, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport> ReportAsync(Guid productId, Guid reviewId, DTOs.Reviews.ReviewReportInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < ReviewReportLimits.MinimumReasonLength || request.Reason.Trim().Length > ReviewReportLimits.MaximumReasonLength)
            throw new ValidationAppException();
        var review = await reviews.GetByIdAsync(reviewId, cancellationToken) ?? throw new NotFoundAppException();
        if (review.ProductId != productId)
            throw new NotFoundAppException();
        if (review.UserId == actorUserId)
            throw new ConflictAppException(AppErrorCodes.CannotReportOwnReview);
        if (await reviews.ReportExistsAsync(reviewId, actorUserId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.ReviewAlreadyReported);

        return await CreateReviewReportAndReadAsync(new Entities.Reviews.ProductReviewReport
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            ReviewId = reviewId,
            ReporterUserId = actorUserId,
            Reason = request.Reason.Trim(),
            Status = ReviewReportStatuses.Pending
        }, actorUserId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await reviews.GetPendingReportsAsync(cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport> ResolveReportAsync(Guid reportId, DTOs.Reviews.ReviewReportResolutionInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (request.Status is not ReviewReportStatuses.Resolved and not ReviewReportStatuses.Dismissed || request.Resolution?.Length > ReviewReportLimits.MaximumResolutionLength)
            throw new ValidationAppException();

        return await ResolveReviewReportAndReadAsync(reportId, request.Status, request.Resolution?.Trim(), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Reviews.ProductReview> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await SetReviewPublishedAndReadAsync(reviewId, isPublished, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteMineAsync(Guid reviewId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await reviews.SoftDeleteAsync(reviewId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task<Entities.Reviews.ProductReviewReport> CreateReviewReportAndReadAsync(Entities.Reviews.ProductReviewReport report, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await reviews.CreateReportAsync(report, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Reviews.ProductReviewReport result = Guard.Found(await reviews.GetReportByIdAsync(report.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Reviews.ProductReview?> SetReviewPublishedAndReadAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await reviews.GetByIdAsync(reviewId, cancellationToken));

            var changed = await reviews.SetPublishedAsync(reviewId, isPublished, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Reviews.ProductReview? result = Guard.Found(await reviews.GetByIdAsync(reviewId, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Reviews.ProductReview?> UpdateReviewAndReadAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await reviews.GetByIdAsync(review.Id, cancellationToken));

            var changed = await reviews.UpdateAsync(review, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Reviews.ProductReview? result = Guard.Found(await reviews.GetByIdAsync(review.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Reviews.ProductReview> CreateReviewAndReadAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await reviews.CreateAsync(review, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Reviews.ProductReview result = Guard.Found(await reviews.GetByIdAsync(review.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Reviews.ProductReviewReport?> ResolveReviewReportAndReadAsync(Guid reportId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await reviews.GetReportByIdAsync(reportId, cancellationToken));

            var changed = await reviews.ResolveReportAsync(reportId, status, resolution, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Reviews.ProductReviewReport? result = Guard.Found(await reviews.GetReportByIdAsync(reportId, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
