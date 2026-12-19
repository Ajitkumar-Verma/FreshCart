using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Notifications;
using System.Data;

namespace FreshCart.Repository.Notifications;
public sealed class OrderEmailRepository : IOrderEmailRepository
{
    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Notifications.OrderEmail email, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderEmailsCreate,
            new
            {
                email.Id,
                email.OrderId,
                email.UserId,
                email.Recipient,
                email.Title,
                email.Message,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateInboxAsync(IUnitOfWork unitOfWork, Entities.Notifications.OrderEmail email, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderEmailsCreateInbox,
            new
            {
                email.Id,
                email.UserId,
                email.Title,
                email.Message,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ClaimAsync(IUnitOfWork unitOfWork, Guid leaseToken, int leaseSeconds)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrderEmailsClaim,
            new
            {
                LeaseToken = leaseToken,
                LeaseSeconds = leaseSeconds
            }
        );
    }

    public async Task CompleteAsync(IUnitOfWork unitOfWork, Guid id, Guid leaseToken, byte status, DateTime nextAttemptAt)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.OrderEmailsComplete,
            new
            {
                Id = id,
                LeaseToken = leaseToken,
                Status = status,
                NextAttemptAt = nextAttemptAt
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> RetryFailedAsync(IUnitOfWork unitOfWork, Guid id, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.OrderEmailsRetryFailed,
            new
            {
                Id = id,
                ActorUserId = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Notifications.OrderEmailPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Notifications.OrderEmailPageRecord>(unitOfWork, StoredProcedures.OrderEmailGetPage, page, new { Status = status });
    }

    public async Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(IUnitOfWork unitOfWork, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Notifications.OrderEmail>(
            StoredProcedures.OrderEmailsGetRecent,
            new
            {
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Notifications.OrderEmail?> GetClaimedAsync(IUnitOfWork unitOfWork, Guid leaseToken)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Notifications.OrderEmail>(
            StoredProcedures.OrderEmailsGetClaimed,
            new
            {
                LeaseToken = leaseToken
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
