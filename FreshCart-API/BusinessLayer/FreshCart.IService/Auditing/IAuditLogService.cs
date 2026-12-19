using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Auditing;
/// <summary>Reads and records audit log entries.</summary>
public interface IAuditLogService
{
    /// <summary>Returns audit entries matching the supplied filters and result limit.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="action">Action.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Auditing.AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take);

    /// <summary>Records a completed action by the authenticated actor.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="action">Action.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="entityId">Entity Id.</param>
    /// <param name="details">Details.</param>
    /// <returns>The operation result.</returns>
    Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details);

    /// <summary>Pages audit history with the account, entity, action and date filters, a search and sorting.</summary>
    /// <param name="request">The validated-by-service page request.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Auditing.AuditLogEntry>> GetPageAsync(DTOs.Auditing.AuditLogPageInput request);
}
