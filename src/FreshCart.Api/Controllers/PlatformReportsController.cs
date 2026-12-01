using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Reports;
using FreshCart.IService.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;

[ApiController]
[Route(ApiRoutes.PlatformReports)]
[Authorize(Roles = AppRoles.PlatformAdmin)]
public sealed class PlatformReportsController(IReportService reports, IErrorLocalizer localizer, ILogger<PlatformReportsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns platform sales totals over an inclusive date range.</summary>
    /// <param name="fromDate">Start date in UTC.</param>
    /// <param name="toDate">End date in UTC, inclusive.</param>
    /// <param name="cancellationToken">Cancels the report query.</param>
    /// <response code="200">Returns platform sales totals.</response>
    /// <response code="400">The date range is invalid or exceeds one year.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The report could not be generated.</response>
    [HttpGet(ApiRoutes.PlatformSalesReport)]
    [ProducesResponseType(typeof(ApiResponse<SalesSummary>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSales([FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await reports.GetPlatformSalesAsync(fromDate, toDate, cancellationToken));
        }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }
}
