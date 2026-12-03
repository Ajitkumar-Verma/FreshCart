using FreshCart.Common.Auditing;

namespace FreshCart.IRepository.Auditing;

public interface IAuditLogRepository
{

    /// <summary>Reads audit entries matching the supplied filters and result limit.</summary>
    Task<IReadOnlyList<AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default);

    /// <summary>Inserts one audit entry in the current transaction.</summary>
    Task CreateAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
