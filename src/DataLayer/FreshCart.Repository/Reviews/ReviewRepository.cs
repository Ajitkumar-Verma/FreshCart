using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.Common.Reviews;
using FreshCart.IRepository.Reviews;
using System.Data;

namespace FreshCart.Repository.Reviews;

public sealed class ReviewRepository(IUnitOfWork unitOfWork) : IReviewRepository
{
    public async Task<ProductReview?> GetByIdAsync(Guid reviewId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.GetById,
                    parameters: new
                    {
                        ReviewId = reviewId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductReview>(command);
            }, cancellationToken);
    }

    public async Task<bool> ReportExistsAsync(Guid reviewId, Guid reporterUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.ReportExists,
                    parameters: new
                    {
                        ReviewId = reviewId,
                        ReporterUserId = reporterUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<ProductReviewReport> CreateReportAsync(ProductReviewReport report, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.ReportCreate,
                    parameters: new
                    {
                        report.Id,
                        report.ReviewId,
                        report.ReporterUserId,
                        report.Reason,
                        CreatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ProductReviewReport>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.ReportGetPending,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<ProductReviewReport>(command)).AsList();
            }, cancellationToken);
    }

    public async Task<ProductReviewReport?> ResolveReportAsync(Guid reportId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.ReportResolve,
                    parameters: new
                    {
                        ReportId = reportId,
                        Status = status,
                        Resolution = resolution,
                        ReviewedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductReviewReport>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.GetByProduct,
                    parameters: new
                    {
                        ProductId = productId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<ProductReview>(command)).AsList();
            }, cancellationToken);
    }

    public async Task<ProductReview?> GetByOrderItemAsync(Guid userId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.GetByOrderItem,
                    parameters: new
                    {
                        UserId = userId,
                        OrderItemId = orderItemId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductReview>(command);
            }, cancellationToken);
    }

    public async Task<bool> CanReviewOrderItemAsync(Guid userId, Guid productId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.CanReviewOrderItem,
                    parameters: new
                    {
                        UserId = userId,
                        ProductId = productId,
                        OrderItemId = orderItemId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<ProductReview> CreateAsync(ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.Create,
                    parameters: new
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
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ProductReview>(command);
            }, cancellationToken);
    }

    public async Task<ProductReview?> UpdateAsync(ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.Update,
                    parameters: new
                    {
                        review.Id,
                        review.UserId,
                        review.Rating,
                        review.Comment,
                        UpdatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductReview>(command);
            }, cancellationToken);
    }

    public async Task<ProductReview?> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.SetPublished,
                    parameters: new
                    {
                        ReviewId = reviewId,
                        IsPublished = isPublished,
                        UpdatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProductReview>(command);
            }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid reviewId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reviews.SoftDelete,
                    parameters: new
                    {
                        ReviewId = reviewId,
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }
}
