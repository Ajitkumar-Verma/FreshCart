using Microsoft.Extensions.Configuration;
using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Auditing;
using FreshCart.IService.Auditing;

namespace FreshCart.Service.Auditing;
public sealed class AuditLogService(
    IAuditLogRepository auditLogs,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IAuditLogService
{
    public async Task<IReadOnlyList<Entities.Auditing.AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (take is < 1 or > 200 || fromDate.HasValue && toDate.HasValue && fromDate > toDate)
            throw new ValidationAppException();

        return await auditLogs.GetAsync(actorUserId, entityName, action, fromDate, toDate, take, cancellationToken);
    }

    public Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details, CancellationToken cancellationToken = default)
    {
        return auditLogs.CreateAsync(actorUserId, action, entityName, entityId, details, cancellationToken);
    }
}
