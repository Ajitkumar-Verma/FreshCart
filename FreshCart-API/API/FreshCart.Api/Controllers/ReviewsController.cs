using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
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
/// <summary>Reads product reviews and handles customer and moderator review actions.</summary>
/// <param name="reviews">Reviews.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.ProductReviews)]
public sealed class ReviewsController(IReviewService reviews, IErrorLocalizer localizer, ILogger<ReviewsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists public reviews for a product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <response code="200">Returns published reviews.</response>
    /// <response code="500">Reviews could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Reviews.ProductReviewResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByProduct([FromRoute] Guid productId)
    {
        try
        {
            var details = await reviews.GetByProductAsync(productId);
            var response = mapper.Map<IReadOnlyList<DTOs.Reviews.ProductReview>, IReadOnlyList<ResponseDTOs.Get.Reviews.ProductReviewResponse>>(details);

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

    /// <summary>Pages public reviews for a product with server-side search and sorting.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (comment text), sort (createdOn, rating) and direction (asc or desc); the default is newest first.</param>
    /// <response code="200">Returns one page of published reviews with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort or direction is invalid.</response>
    /// <response code="500">Reviews could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ProductReviewPage)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Reviews.ProductReviewResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPageByProduct([FromRoute] Guid productId, [FromQuery] SortablePageRequest request)
    {
        try
        {
            var details = await reviews.GetPageByProductAsync(productId, request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Reviews.ProductReview>, PageResult<ResponseDTOs.Get.Reviews.ProductReviewResponse>>(details));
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

    /// <summary>Returns the number and average rating of the published reviews of a product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <response code="200">Returns the review count and average rating.</response>
    /// <response code="500">The summary could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ProductReviewSummary)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reviews.ProductReviewSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSummary([FromRoute] Guid productId)
    {
        try
        {
            var details = await reviews.GetSummaryAsync(productId);

            return CreateSuccessResponse(mapper.Map<DTOs.Reviews.ProductReviewSummary, ResponseDTOs.Get.Reviews.ProductReviewSummaryResponse>(details));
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

    /// <summary>Creates or updates a review for an item from a delivered order.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="orderItemId">Purchased order item GUID.</param>
    /// <param name="request">Rating and optional review comment.</param>
    /// <response code="200">Review saved.</response>
    /// <response code="400">Rating or comment is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The order item was not purchased by this user or was not delivered.</response>
    /// <response code="500">The review could not be saved.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ProductReviewByOrderItem)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reviews.ProductReviewResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Submit([FromRoute] Guid productId, [FromRoute] Guid orderItemId, [FromBody] PutDTOs.Reviews.SubmitReviewRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Reviews.SubmitReviewRequest, DTOs.Reviews.ProductReviewInput>(request);

            var details = await reviews.SubmitAsync(productId, orderItemId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Reviews.ProductReview, ResponseDTOs.Get.Reviews.ProductReviewResponse>(details);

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

    /// <summary>Reports another customer's review for platform moderation.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="reviewId">Review GUID.</param>
    /// <param name="request">Reason this review should be checked.</param>
    /// <response code="201">The report was submitted.</response>
    /// <response code="400">The report reason is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The review does not exist for this product.</response>
    /// <response code="409">The caller cannot report their own review or has already reported it.</response>
    /// <response code="500">The report could not be submitted.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.ProductReviewReport)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reviews.ProductReviewReportResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Report([FromRoute] Guid productId, [FromRoute] Guid reviewId, [FromBody] PostDTOs.Reviews.ReportReviewRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Reviews.ReportReviewRequest, DTOs.Reviews.ReviewReportInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Reviews.ProductReviewReport, ResponseDTOs.Get.Reviews.ProductReviewReportResponse>(await reviews.ReportAsync(productId, reviewId, requestDto, GetActorId())), StatusCodes.Status201Created);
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

    /// <summary>Changes review visibility for platform moderation.</summary>
    /// <param name="reviewId">Review GUID.</param>
    /// <param name="isPublished">Whether the review is visible publicly.</param>
    /// <response code="200">Review visibility updated.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="404">Review was not found.</response>
    /// <response code="500">Review could not be moderated.</response>
    /// <returns>The operation result.</returns>
    [HttpPatch(ApiRoutes.ReviewModeration)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Reviews.ProductReviewResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SetPublished([FromRoute] Guid reviewId, [FromQuery] bool isPublished)
    {
        try
        {
            var details = await reviews.SetPublishedAsync(reviewId, isPublished, GetActorId());
            var response = mapper.Map<DTOs.Reviews.ProductReview, ResponseDTOs.Get.Reviews.ProductReviewResponse>(details);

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

    /// <summary>Soft-deletes the authenticated customer's review.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Review deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">An owned review was not found.</response>
    /// <response code="500">Review could not be deleted.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.ReviewMineById)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteMine([FromRoute] DeleteDTOs.Reviews.DeleteReviewsMineRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Reviews.DeleteReviewsMineRequest, DTOs.Reviews.DeleteReviewsMineInput>(request);

            await reviews.DeleteMineAsync(routeInput.ReviewId, GetActorId());

            return CreateSuccessResponse(true);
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
