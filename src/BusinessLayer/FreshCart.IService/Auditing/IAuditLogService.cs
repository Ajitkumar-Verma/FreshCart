using FreshCart.Common.Auditing;

namespace FreshCart.IService.Auditing;

public interface IAuditLogService
{

    /// <summary>Returns audit entries matching the supplied filters and result limit.</summary>
    Task<IReadOnlyList<AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default);

    /// <summary>Records a completed action by the authenticated actor.</summary>
    Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
