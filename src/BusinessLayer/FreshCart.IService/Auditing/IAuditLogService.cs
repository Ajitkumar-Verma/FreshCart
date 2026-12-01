using FreshCart.Common.Auditing;

namespace FreshCart.IService.Auditing;

public interface IAuditLogService
{
    Task<IReadOnlyList<AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default);

    Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
