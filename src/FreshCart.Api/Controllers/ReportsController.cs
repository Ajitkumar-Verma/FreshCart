using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Reports;
using FreshCart.IService.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;

[ApiController]
[Route(ApiRoutes.ShopReports)]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
public sealed class ReportsController(IReportService reports, IErrorLocalizer localizer, ILogger<ReportsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns sales totals for a shop over an inclusive date range.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="fromDate">Start date in UTC.</param>
    /// <param name="toDate">End date in UTC, inclusive.</param>
    /// <param name="cancellationToken">Cancels the report query.</param>
    /// <response code="200">Returns shop sales totals.</response>
    /// <response code="400">The date range is invalid or exceeds one year.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">The report could not be generated.</response>
    [HttpGet(ApiRoutes.ShopSalesReport)]
    [ProducesResponseType(typeof(ApiResponse<SalesSummary>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopSales([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await reports.GetShopSalesAsync(shopId, GetActorId(), fromDate, toDate, cancellationToken));
        }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }

    /// <summary>Returns the highest selling products for a shop over an inclusive date range.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="fromDate">Start date in UTC.</param>
    /// <param name="toDate">End date in UTC, inclusive.</param>
    /// <param name="take">Maximum products to return, from 1 through 100.</param>
    /// <param name="cancellationToken">Cancels the report query.</param>
    /// <response code="200">Returns product sales rankings.</response>
    /// <response code="400">The date range or result limit is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">The report could not be generated.</response>
    [HttpGet(ApiRoutes.ShopPopularProductsReport)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<PopularProductReportItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopPopularProducts([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int take = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            return CreateSuccessResponse(await reports.GetPopularProductsAsync(shopId, GetActorId(), fromDate, toDate, take, cancellationToken));
        }
        catch (OperationCanceledException) { throw; }
        catch (AppException exception) { return CreateErrorResponse(exception); }
        catch (Exception exception) { return CreateInternalErrorResponse(exception); }
    }

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);
        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}

