using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reviews;
using System.Data;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;

namespace FreshCart.Repository.Reviews;
public sealed class ReviewRepository : IReviewRepository
{
    public async Task<Entities.Reviews.ProductReview?> GetByIdAsync(IUnitOfWork unitOfWork, Guid reviewId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(
            StoredProcedures.ReviewsGetById,
            new
            {
                ReviewId = reviewId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ReportExistsAsync(IUnitOfWork unitOfWork, Guid reviewId, Guid reporterUserId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.ReviewsReportExists,
            new
            {
                ReviewId = reviewId,
                ReporterUserId = reporterUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateReportAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReviewReport report, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsReportCreate,
            new
            {
                report.Id,
                report.ReviewId,
                report.ReporterUserId,
                report.Reason,
                CreatedBy = actorUserId
            });
    }

    public Task<PageResult<Entities.Reviews.ProductReviewReport>> GetPendingReportPageAsync(IUnitOfWork unitOfWork, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Reviews.ProductReviewReport>(unitOfWork, StoredProcedures.ReviewsReportGetPendingPage, page, new { PendingStatus = ReviewReportStatuses.Pending });
    }

    public Task<PageResult<Entities.Reviews.ProductReview>> GetPageByProductAsync(IUnitOfWork unitOfWork, PageArguments page, Guid productId)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Reviews.ProductReview>(unitOfWork, StoredProcedures.ReviewsGetPage, page, new { ProductId = productId });
    }

    public async Task<Entities.Reviews.ProductReviewSummary> GetSummaryAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<Entities.Reviews.ProductReviewSummary>(
            StoredProcedures.ReviewsGetSummary,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Reviews.ProductReviewReport>(
            StoredProcedures.ReviewsReportGetPending,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<bool> ResolveReportAsync(IUnitOfWork unitOfWork, Guid reportId, byte status, string? resolution, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsReportResolve,
            new
            {
                ReportId = reportId,
                Status = status,
                Resolution = resolution,
                ReviewedBy = actorUserId
            });
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Reviews.ProductReview>(
            StoredProcedures.ReviewsGetByProduct,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Reviews.ProductReview?> GetByOrderItemAsync(IUnitOfWork unitOfWork, Guid userId, Guid orderItemId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(
            StoredProcedures.ReviewsGetByOrderItem,
            new
            {
                UserId = userId,
                OrderItemId = orderItemId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CanReviewOrderItemAsync(IUnitOfWork unitOfWork, Guid userId, Guid productId, Guid orderItemId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.ReviewsCanReviewOrderItem,
            new
            {
                UserId = userId,
                ProductId = productId,
                OrderItemId = orderItemId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsCreate,
            new
            {
                review.Id,
                review.ProductId,
                review.UserId,
                review.OrderItemId,
                review.Rating,
                review.Comment,
                review.IsPublished,
                CreatedBy = actorUserId
            });
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Reviews.ProductReview review, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsUpdate,
            new
            {
                review.Id,
                review.UserId,
                review.Rating,
                review.Comment,
                UpdatedBy = actorUserId
            });
    }

    public async Task<bool> SetPublishedAsync(IUnitOfWork unitOfWork, Guid reviewId, bool isPublished, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsSetPublished,
            new
            {
                ReviewId = reviewId,
                IsPublished = isPublished,
                UpdatedBy = actorUserId
            });
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid reviewId, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ReviewsSoftDelete,
            new
            {
                ReviewId = reviewId,
                UserId = userId
            });
    }

    public async Task<Entities.Reviews.ProductReviewReport?> GetReportByIdAsync(IUnitOfWork unitOfWork, Guid reportId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReviewReport>(
            StoredProcedures.ReviewsGetReportById,
            new
            {
                ReportId = reportId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
