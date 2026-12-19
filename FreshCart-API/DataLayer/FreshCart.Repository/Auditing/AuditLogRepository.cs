using FreshCart.Common.Contracts;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auditing;
using System.Data;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.Repository.Auditing;

public sealed class AuditLogRepository : IAuditLogRepository
{
    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid actorUserId, string action, string entityName, string entityId, string details)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuditingCreate,
            new
            {
                ActorUserId = actorUserId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Auditing.AuditLogEntry>> GetAsync(IUnitOfWork unitOfWork, Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Auditing.AuditLogEntry>(
            StoredProcedures.AuditingGet,
            new
            {
                ActorUserId = actorUserId,
                EntityName = string.IsNullOrWhiteSpace(entityName) ? null : entityName.Trim(),
                Action = string.IsNullOrWhiteSpace(action) ? null : action.Trim(),
                FromDate = fromDate,
                ToDate = toDate,
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Auditing.AuditLogPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Auditing.AuditLogPageRecord>(unitOfWork, StoredProcedures.AuditingGetPage, page, new { ActorUserId = actorUserId, EntityName = entityName, Action = action, FromDate = fromDate, ToDate = toDate });
    }
}
