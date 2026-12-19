using GetDTOs = FreshCart.Common.Requests.Get;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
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
    public async Task<IActionResult> Get([FromQuery] Guid? actorUserId, [FromQuery] string? entityName, [FromQuery] string? action, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] int take = 100)
    {
        try
        {
            var details = await auditLogs.GetAsync(actorUserId, entityName, action, fromDate, toDate, take);
            var response = mapper.Map<IReadOnlyList<DTOs.Auditing.AuditLogEntry>, IReadOnlyList<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>(details);

            return CreateSuccessResponse(response);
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

    /// <summary>Pages audit history for platform administrators with server-side filters, search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (record, account, entity or action), sort (record, actor, action, date), direction (asc or desc), actorUserId, entityName, action, fromDate and toDate.</param>
    /// <response code="200">Returns one page of audit rows with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The audit history could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AuditLogPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromQuery] GetDTOs.Auditing.SearchAuditLogsRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Auditing.SearchAuditLogsRequest, DTOs.Auditing.AuditLogPageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await auditLogs.GetPageAsync(requestDto);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Auditing.AuditLogEntry>, PageResult<ResponseDTOs.Get.Auditing.AuditLogEntryResponse>>(serviceResult));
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
