using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
[ApiController]
[Route(ApiRoutes.ReviewReports)]
[Authorize(Roles = AppRoles.PlatformAdmin)]
public sealed class ReviewReportsController(IReviewService reviews, IErrorLocalizer localizer, ILogger<ReviewReportsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists review reports that need platform administrator attention.</summary>
    /// <response code="200">Returns pending review reports.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The reports could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ReviewReportsPending)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPending()
    {
        try
        {
            var details = await reviews.GetPendingReportsAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Reviews.ProductReviewReport>, IReadOnlyList<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>>(details);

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

    /// <summary>Pages review reports that need platform administrator attention with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (report reason), sort (createdOn, reason) and direction (asc or desc); the default is oldest first.</param>
    /// <response code="200">Returns one page of pending review reports with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort or direction is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The reports could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ReviewReportsPendingPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPendingPage([FromQuery] SortablePageRequest request)
    {
        try
        {
            var details = await reviews.GetPendingReportPageAsync(request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Reviews.ProductReviewReport>, PageResult<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>>(details));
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

    /// <summary>Records a platform decision on a review report.</summary>
    /// <param name="reportId">Review report GUID.</param>
    /// <param name="request">Resolved or dismissed status and optional note.</param>
    /// <response code="200">The report was reviewed.</response>
    /// <response code="400">The requested status is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="404">The report is missing or already closed.</response>
    /// <response code="500">The report could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ReviewReportResolution)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Resolve([FromRoute] Guid reportId, [FromBody] PutDTOs.Reviews.ResolveReviewReportRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Reviews.ResolveReviewReportRequest, DTOs.Reviews.ReviewReportResolutionInput>(request);

            var actorId = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var parsedActorId) ? parsedActorId : throw new UnauthorizedAppException();

            var details = await reviews.ResolveReportAsync(reportId, requestDto, actorId);
            var response = mapper.Map<DTOs.Reviews.ProductReviewReport, ResponseDTOs.Get.Reviews.ProductReviewReportResponse>(details);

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
}
