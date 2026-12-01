using Dapper;
using FreshCart.Common.Auditing;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auditing;
using System.Data;

namespace FreshCart.Repository.Auditing;

public sealed class AuditLogRepository(IUnitOfWork unitOfWork) : IAuditLogRepository
{
    public async Task CreateAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auditing.Create,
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
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auditing.Get,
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
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<AuditLogEntry>(command)).AsList();
            }, cancellationToken);
    }
}
