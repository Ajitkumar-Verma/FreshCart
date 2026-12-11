using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
[ApiController]
[Route(ApiRoutes.ShopReports)]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
public sealed class ReportsController(IReportService reports, IErrorLocalizer localizer, ILogger<ReportsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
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
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopSalesReport)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reports.SalesSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopSales([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await reports.GetShopSalesAsync(shopId, GetActorId(), fromDate, toDate, cancellationToken);
            var details = mapper.Map<Entities.Reports.SalesSummary, DTOs.Reports.SalesSummary>(serviceResult);
            var response = mapper.Map<DTOs.Reports.SalesSummary, ResponseDTOs.Get.Reports.SalesSummaryResponse>(details);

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
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopPopularProductsReport)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Reports.PopularProductReportItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetShopPopularProducts([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, [FromQuery] int take = 10, CancellationToken cancellationToken = default)
    {
        try
        {
            var serviceResult = await reports.GetPopularProductsAsync(shopId, GetActorId(), fromDate, toDate, take, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Reports.PopularProductReportItem>, IReadOnlyList<DTOs.Reports.PopularProductReportItem>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Reports.PopularProductReportItem>, IReadOnlyList<ResponseDTOs.Get.Reports.PopularProductReportItemResponse>>(details);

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

    /// <summary>Returns scoped operational cohorts, per-currency money and current slot-capacity references.</summary>
    /// <param name="shopId">Authorized shop.</param>
    /// <param name="fromDate">UTC start date, inclusive.</param>
    /// <param name="toDate">UTC end date, inclusive, within one year.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OperationalReport)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reports.OperationsReportResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Operations([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await reports.GetOperationsAsync(shopId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), fromDate, toDate, cancellationToken);
            var details = mapper.Map<Entities.Reports.OperationsReport, DTOs.Reports.OperationsReport>(serviceResult);
            var response = mapper.Map<DTOs.Reports.OperationsReport, ResponseDTOs.Get.Reports.OperationsReportResponse>(details);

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

    /// <summary>Rechecks scope and audits a formula-safe operational CSV download; errors use the JSON envelope.</summary>
    /// <param name="shopId">Authorized shop.</param>
    /// <param name="fromDate">UTC start date, inclusive.</param>
    /// <param name="toDate">UTC end date, inclusive, within one year.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OperationalExport)]
    [ProducesResponseType(typeof(byte[]), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> ExportOperations([FromRoute] Guid shopId, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var content = await reports.ExportOperationsAsync(shopId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), fromDate, toDate, cancellationToken);

            return File(content, "text/csv; charset=utf-8", $"freshcart-operations-{fromDate:yyyy-MM-dd}-{toDate:yyyy-MM-dd}.csv");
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

    /// <summary>Rechecks permissions and audits a server-generated sales, product or stock CSV export.</summary>
    /// <param name="shopId">Authorized shop.</param>
    /// <param name="kind">sales, products or stock.</param>
    /// <param name="fromDate">UTC start date inclusive.</param>
    /// <param name="toDate">UTC end date inclusive; ignored for current stock values.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SummaryExport)]
    [ProducesResponseType(typeof(byte[]), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> ExportSummary([FromRoute] Guid shopId, [FromRoute] string kind, [FromQuery] DateTime fromDate, [FromQuery] DateTime toDate, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var content = await reports.ExportSummaryAsync(shopId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), kind, fromDate, toDate, cancellationToken);

            return File(content, "text/csv; charset=utf-8", $"freshcart-{kind}-{fromDate:yyyy-MM-dd}-{toDate:yyyy-MM-dd}.csv");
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

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
