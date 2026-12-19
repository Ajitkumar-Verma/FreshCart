using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auditing;
using FreshCart.IService.Auditing;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.Service.Auditing;

public sealed class AuditLogService(ICoreServices coreServices, IAuditLogRepository auditLogs) : ServiceBase(coreServices), IAuditLogService
{
    public async Task<IReadOnlyList<DTOs.Auditing.AuditLogEntry>> GetAsync(Guid? actorUserId, string? entityName, string? action, DateTime? fromDate, DateTime? toDate, int take)
    {
        Guard.ThrowIf<ValidationAppException>(take is < 1 or > 200 || fromDate.HasValue && toDate.HasValue && fromDate > toDate, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Auditing.AuditLogEntry>, IReadOnlyList<DTOs.Auditing.AuditLogEntry>>(await auditLogs.GetAsync(unitOfWork, actorUserId, entityName, action, fromDate, toDate, take));
    }

    public async Task RecordAsync(Guid actorUserId, string action, string entityName, string entityId, string details)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await auditLogs.CreateAsync(unitOfWork, actorUserId, action, entityName, entityId, details);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
