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
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsGetById, parameters: new { ReviewId = reviewId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
        }, cancellationToken);
    }

    public async Task<bool> ReportExistsAsync(Guid reviewId, Guid reporterUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsReportExists, parameters: new { ReviewId = reviewId, ReporterUserId = reporterUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport> CreateReportAsync(Entities.Reviews.ProductReviewReport report, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsReportCreate, parameters: new { report.Id, report.ReviewId, report.ReporterUserId, report.Reason, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Reviews.ProductReviewReport>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReviewReport>> GetPendingReportsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsReportGetPending, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Reviews.ProductReviewReport>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReviewReport?> ResolveReportAsync(Guid reportId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsReportResolve, parameters: new { ReportId = reportId, Status = status, Resolution = resolution, ReviewedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReviewReport>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Reviews.ProductReview>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsGetByProduct, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Reviews.ProductReview>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview?> GetByOrderItemAsync(Guid userId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsGetByOrderItem, parameters: new { UserId = userId, OrderItemId = orderItemId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
        }, cancellationToken);
    }

    public async Task<bool> CanReviewOrderItemAsync(Guid userId, Guid productId, Guid orderItemId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsCanReviewOrderItem, parameters: new { UserId = userId, ProductId = productId, OrderItemId = orderItemId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview> CreateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsCreate, parameters: new { review.Id, review.ProductId, review.UserId, review.OrderItemId, review.Rating, review.Comment, review.IsPublished, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Reviews.ProductReview>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview?> UpdateAsync(Entities.Reviews.ProductReview review, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsUpdate, parameters: new { review.Id, review.UserId, review.Rating, review.Comment, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Reviews.ProductReview?> SetPublishedAsync(Guid reviewId, bool isPublished, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsSetPublished, parameters: new { ReviewId = reviewId, IsPublished = isPublished, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Reviews.ProductReview>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid reviewId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReviewsSoftDelete, parameters: new { ReviewId = reviewId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
