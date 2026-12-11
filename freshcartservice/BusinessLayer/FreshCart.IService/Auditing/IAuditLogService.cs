using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Auditing;
public interface IAuditLogService
{
    /// <summary>Returns audit entries matching the supplied filters and result limit.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="action">Action.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auditing.AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default);

    /// <summary>Records a completed action by the authenticated actor.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="action">Action.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="entityId">Entity Id.</param>
    /// <param name="details">Details.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default);
}
