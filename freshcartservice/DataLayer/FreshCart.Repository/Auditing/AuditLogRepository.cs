using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auditing;
using System.Data;

namespace FreshCart.Repository.Auditing;
public sealed class AuditLogRepository(IUnitOfWork unitOfWork) : IAuditLogRepository
{
    public async Task CreateAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AuditingCreate,
            parameters: new
            {
                ActorUserId = actorUserId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<Entities.Auditing.AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AuditingGet,
            parameters: new
            {
                ActorUserId = actorUserId,
                EntityName = string.IsNullOrWhiteSpace(entityName) ? null : entityName.Trim(),
                Action = string.IsNullOrWhiteSpace(action) ? null : action.Trim(),
                FromDate = fromDate,
                ToDate = toDate,
                Take = take
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Auditing.AuditLogEntry>(command)).AsList();
    }
}
