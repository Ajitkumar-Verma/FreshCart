using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reviews;
using FreshCart.IService.Reviews;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Reviews;
public sealed class ReviewService(ICoreServices coreServices, IReviewRepository reviews) : ServiceBase(coreServices), IReviewService
{
    public async Task<IReadOnlyList<DTOs.Reviews.ProductReview>> GetByProductAsync(Guid productId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Reviews.ProductReview>, IReadOnlyList<DTOs.Reviews.ProductReview>>(await reviews.GetByProductAsync(unitOfWork, productId));
    }

    public async Task<PageResult<DTOs.Reviews.ProductReview>> GetPageByProductAsync(Guid productId, SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.Reviews);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await reviews.GetPageByProductAsync(unitOfWork, page, productId);

        return rows.Map(Mapper.Map<DTOs.Reviews.ProductReview>);
    }

    public async Task<DTOs.Reviews.ProductReviewSummary> GetSummaryAsync(Guid productId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<DTOs.Reviews.ProductReviewSummary>(await reviews.GetSummaryAsync(unitOfWork, productId));
    }

    public async Task<DTOs.Reviews.ProductReview> SubmitAsync(Guid productId, Guid orderItemId, DTOs.Reviews.ProductReviewInput request, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(request.Rating is < 1 or > 5, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.ThrowIfNot<ForbiddenAppException>(await reviews.CanReviewOrderItemAsync(unitOfWork, actorUserId, productId, orderItemId), AppErrorCodes.Forbidden);

            Entities.Reviews.ProductReview result;
            var existing = await reviews.GetByOrderItemAsync(unitOfWork, actorUserId, orderItemId);
            if (existing is not null)
            {
                existing.Rating = request.Rating;
                existing.Comment = request.Comment?.Trim();

                result = Guard.Found(await UpdateReviewAndReadAsync(unitOfWork, existing, actorUserId));
            }
            else
            {
                var review = Mapper.Map<Entities.Reviews.ProductReview>(request);
                review.Id = unitOfWork.GeneratePrimaryKey();
                review.ProductId = productId;
                review.UserId = actorUserId;
                review.OrderItemId = orderItemId;
                review.Comment = request.Comment?.Trim();
                review.IsPublished = true;

                result = await CreateReviewAndReadAsync(unitOfWork, review, actorUserId);
            }

            await unitOfWork.Save();

            return Mapper.Map<Entities.Reviews.ProductReview, DTOs.Reviews.ProductReview>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Reviews.ProductReviewReport> ReportAsync(Guid productId, Guid reviewId, DTOs.Reviews.ReviewReportInput request, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Reason) || request.Reason.Trim().Length < ReviewReportLimits.MinimumReasonLength || request.Reason.Trim().Length > ReviewReportLimits.MaximumReasonLength, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var review = Guard.Found(await reviews.GetByIdAsync(unitOfWork, reviewId));
            Guard.ThrowIf<NotFoundAppException>(review.ProductId != productId, AppErrorCodes.NotFound);
            Guard.ThrowIf<ConflictAppException>(review.UserId == actorUserId, AppErrorCodes.CannotReportOwnReview);
            Guard.ThrowIf<ConflictAppException>(await reviews.ReportExistsAsync(unitOfWork, reviewId, actorUserId), AppErrorCodes.ReviewAlreadyReported);

            var report = Mapper.Map<Entities.Reviews.ProductReviewReport>(request);
            report.Id = unitOfWork.GeneratePrimaryKey();
            report.ReviewId = reviewId;
            report.ReporterUserId = actorUserId;
            report.Reason = request.Reason.Trim();
            report.Status = ReviewReportStatuses.Pending;

            var result = await CreateReviewReportAndReadAsync(unitOfWork, report, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Reviews.ProductReviewReport, DTOs.Reviews.ProductReviewReport>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Reviews.ProductReviewReport>> GetPendingReportsAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Reviews.ProductReviewReport>, IReadOnlyList<DTOs.Reviews.ProductReviewReport>>(await reviews.GetPendingReportsAsync(unitOfWork));
    }

    public async Task<PageResult<DTOs.Reviews.ProductReviewReport>> GetPendingReportPageAsync(SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.ReviewReports);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await reviews.GetPendingReportPageAsync(unitOfWork, page);

        return rows.Map(Mapper.Map<DTOs.Reviews.ProductReviewReport>);
    }

    public async Task<DTOs.Reviews.ProductReviewReport> ResolveReportAsync(Guid reportId, DTOs.Reviews.ReviewReportResolutionInput request, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(request.Status is not ReviewReportStatuses.Resolved and not ReviewReportStatuses.Dismissed || request.Resolution?.Length > ReviewReportLimits.MaximumResolutionLength, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var result = Guard.Found(await ResolveReviewReportAndReadAsync(unitOfWork, reportId, request.Status, request.Resolution?.Trim(), actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<Entities.Reviews.ProductReviewReport, DTOs.Reviews.ProductReviewReport>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Reviews.ProductReview> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var result = Guard.Found(await SetReviewPublishedAndReadAsync(unitOfWork, reviewId, isPublished, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<Entities.Reviews.ProductReview, DTOs.Reviews.ProductReview>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteMineAsync(Guid reviewId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIfNot<NotFoundAppException>(await reviews.SoftDeleteAsync(unitOfWork, reviewId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Creates a review report and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="report">The report to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created report.</returns>
    private async Task<Entities.Reviews.ProductReviewReport> CreateReviewReportAndReadAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReviewReport report, Guid actorUserId)
    {
        var changed = await reviews.CreateReportAsync(unitOfWork, report, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await reviews.GetReportByIdAsync(unitOfWork, report.Id));
    }

    /// <summary>Changes the published flag and reads the review back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="reviewId">The review to change.</param>
    /// <param name="isPublished">The new published flag.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The changed review, or null when nothing changed.</returns>
    private async Task<Entities.Reviews.ProductReview?> SetReviewPublishedAndReadAsync(IUnitOfWork unitOfWork, Guid reviewId, bool isPublished, Guid actorUserId)
    {
        Guard.Found(await reviews.GetByIdAsync(unitOfWork, reviewId));

        var changed = await reviews.SetPublishedAsync(unitOfWork, reviewId, isPublished, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await reviews.GetByIdAsync(unitOfWork, reviewId));
    }

    /// <summary>Updates a review and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="review">The review values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated review, or null when nothing changed.</returns>
    private async Task<Entities.Reviews.ProductReview?> UpdateReviewAndReadAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId)
    {
        Guard.Found(await reviews.GetByIdAsync(unitOfWork, review.Id));

        var changed = await reviews.UpdateAsync(unitOfWork, review, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await reviews.GetByIdAsync(unitOfWork, review.Id));
    }

    /// <summary>Creates a review and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="review">The review to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created review.</returns>
    private async Task<Entities.Reviews.ProductReview> CreateReviewAndReadAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId)
    {
        var changed = await reviews.CreateAsync(unitOfWork, review, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await reviews.GetByIdAsync(unitOfWork, review.Id));
    }

    /// <summary>Resolves a review report and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="reportId">The report to resolve.</param>
    /// <param name="status">The resolution status.</param>
    /// <param name="resolution">The optional resolution note.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The resolved report, or null when nothing changed.</returns>
    private async Task<Entities.Reviews.ProductReviewReport?> ResolveReviewReportAndReadAsync(IUnitOfWork unitOfWork, Guid reportId, byte status, string? resolution, Guid actorUserId)
    {
        Guard.Found(await reviews.GetReportByIdAsync(unitOfWork, reportId));

        var changed = await reviews.ResolveReportAsync(unitOfWork, reportId, status, resolution, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await reviews.GetReportByIdAsync(unitOfWork, reportId));
    }
}
