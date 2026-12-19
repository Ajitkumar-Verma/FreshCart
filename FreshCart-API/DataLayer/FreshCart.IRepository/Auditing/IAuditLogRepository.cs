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
}
