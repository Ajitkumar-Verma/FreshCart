using FreshCart.Common.Auditing;

namespace FreshCart.IRepository.Auditing;

public interface IAuditLogRepository
{
    Task<IReadOnlyList<AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default);

    Task CreateAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
