using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auditing;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
[ApiController]
[Route(ApiRoutes.AuditLogs)]
[Authorize(Roles = AppRoles.PlatformAdmin)]
public sealed class AuditLogsController(IAuditLogService auditLogs, IErrorLocalizer localizer, ILogger<AuditLogsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Searches audit history for platform administrators.</summary>
    /// <param name="actorUserId">Optional actor user GUID filter.</param>
    /// <param name="entityName">Optional entity name filter.</param>
    /// <param name="action">Optional action filter.</param>
    /// <param name="fromDate">Optional inclusive UTC date filter.</param>
    /// <param name="toDate">Optional inclusive UTC date filter.</param>
    /// <param name="take">Maximum rows to return, from 1 through 200.</param>
    /// <param name="cancellationToken">Cancels the database query.</param>
    /// <response code="200">Returns matching audit rows.</response>
    /// <response code="400">A filter or result limit is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The audit history could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromQuery] Guid? actorUserId, [FromQuery] string? entityName, [FromQuery] string? action, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] int take = 100, CancellationToken cancellationToken = default)
    {
        try
        {
            var serviceResult = await auditLogs.GetAsync(actorUserId, entityName, action, fromDate, toDate, take, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Auditing.AuditLogEntry>, IReadOnlyList<DTOs.Auditing.AuditLogEntry>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Auditing.AuditLogEntry>, IReadOnlyList<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>(details);

            return CreateSuccessResponse(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }
}
