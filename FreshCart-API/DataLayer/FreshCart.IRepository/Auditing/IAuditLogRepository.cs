using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Auditing;

/// <summary>Reads and writes audit history.</summary>
public interface IAuditLogRepository
{
    /// <summary>Reads audit entries matching the supplied filters and result limit.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="action">Action.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auditing.AuditLogEntry>> GetAsync(IUnitOfWork unitOfWork, Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take);

    /// <summary>Inserts one audit entry in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="action">Action.</param>
    /// <param name="entityName">Entity Name.</param>
    /// <param name="entityId">Entity Id.</param>
    /// <param name="details">Details.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid actorUserId, string action, string entityName, string entityId, string details);

    /// <summary>Returns one page of audit entries matching the filters, searched by record, account, entity or action.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="actorUserId">actorUserId.</param>
    /// <param name="entityName">entityName.</param>
    /// <param name="action">action.</param>
    /// <param name="fromDate">fromDate.</param>
    /// <param name="toDate">toDate.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Auditing.AuditLogPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate);
}
