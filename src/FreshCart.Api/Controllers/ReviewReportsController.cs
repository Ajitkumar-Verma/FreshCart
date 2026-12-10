using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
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
public sealed class ReviewReportsController(IReviewService reviews, IErrorLocalizer localizer, ILogger<ReviewReportsController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists review reports that need platform administrator attention.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <response code="200">Returns pending review reports.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The reports could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ReviewReportsPending)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Reviews.ProductReviewReportResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPending(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Reviews.ProductReviewReport>, IReadOnlyList<Responses.Get.Reviews.ProductReviewReportResponse>>(mapper.Map<IReadOnlyList<Entities.Reviews.ProductReviewReport>, IReadOnlyList<DTOs.Reviews.ProductReviewReport>>(await reviews.GetPendingReportsAsync(cancellationToken))));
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

    /// <summary>Records a platform decision on a review report.</summary>
    /// <param name="reportId">Review report GUID.</param>
    /// <param name="request">Resolved or dismissed status and optional note.</param>
    /// <param name="cancellationToken">Cancels the update.</param>
    /// <response code="200">The report was reviewed.</response>
    /// <response code="400">The requested status is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="404">The report is missing or already closed.</response>
    /// <response code="500">The report could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ReviewReportResolution)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Reviews.ProductReviewReportResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Resolve([FromRoute] Guid reportId, [FromBody] RequestModels.Put.Reviews.ResolveReviewReportResolutionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Reviews.ResolveReviewReportResolutionRequest, DTOs.Reviews.ReviewReportResolutionInput>(request);

            var actorId = Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var parsedActorId) ? parsedActorId : throw new UnauthorizedAppException();

            return CreateSuccessResponse(mapper.Map<DTOs.Reviews.ProductReviewReport, Responses.Get.Reviews.ProductReviewReportResponse>(mapper.Map<Entities.Reviews.ProductReviewReport, DTOs.Reviews.ProductReviewReport>(await reviews.ResolveReportAsync(reportId, requestDto, actorId, cancellationToken))));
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
