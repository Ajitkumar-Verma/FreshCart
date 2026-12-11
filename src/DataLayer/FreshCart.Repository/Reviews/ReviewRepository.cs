using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reviews;
using System.Data;

namespace FreshCart.Repository.Reviews;
public sealed class ReviewRepository(IUnitOfWork unitOfWork) : IReviewRepository
{
    public async Task<Entities.Reviews.ProductReview?> GetByIdAsync(Guid reviewId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsGetById,
            parameters: new
            {
                ReviewId = reviewId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
    }

    public async Task<bool> ReportExistsAsync(Guid reviewId, Guid reporterUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsReportExists,
            parameters: new
            {
                ReviewId = reviewId,
                ReporterUserId = reporterUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task<bool> CreateReportAsync(Entities.Reviews.ProductReviewReport report, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsReportCreate,
            new
            {
                report.Id,
                report.ReviewId,
                report.ReporterUserId,
                report.Reason,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsReportGetPending,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Reviews.ProductReviewReport>(command)).AsList();
    }

    public async Task<bool> ResolveReportAsync(Guid reportId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsReportResolve,
            new
            {
                ReportId = reportId,
                Status = status,
                Resolution = resolution,
                ReviewedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsGetByProduct,
            parameters: new
            {
                ProductId = productId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Reviews.ProductReview>(command)).AsList();
    }

    public async Task<Entities.Reviews.ProductReview?> GetByOrderItemAsync(Guid userId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsGetByOrderItem,
            parameters: new
            {
                UserId = userId,
                OrderItemId = orderItemId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
    }

    public async Task<bool> CanReviewOrderItemAsync(Guid userId, Guid productId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsCanReviewOrderItem,
            parameters: new
            {
                UserId = userId,
                ProductId = productId,
                OrderItemId = orderItemId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task<bool> CreateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsCreate,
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
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsUpdate,
            new
            {
                review.Id,
                review.UserId,
                review.Rating,
                review.Comment,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsSetPublished,
            new
            {
                ReviewId = reviewId,
                IsPublished = isPublished,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid reviewId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ReviewsSoftDelete,
            new
            {
                ReviewId = reviewId,
                UserId = userId
            },
            cancellationToken
        );
    }

    public async Task<Entities.Reviews.ProductReviewReport?> GetReportByIdAsync(Guid reportId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReviewsGetReportById,
            parameters: new
            {
                ReportId = reportId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReviewReport>(command);
    }
}
