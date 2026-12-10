using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using System.Security.Claims;
using FreshCart.Api.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Support;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FreshCart.Api.Controllers;
/// <summary>Provides participant-authorized order conversations and private attachment downloads.</summary>
/// <param name="support">Support.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
public sealed class SupportController(ISupportService support, IErrorLocalizer localizer, ILogger<SupportController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>OrderCases within the authorized order support conversation.</summary>
    /// <param name="orderId">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportOrderCases)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Support.SupportCaseResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> OrderCases([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Support.SupportCase>, IReadOnlyList<Responses.Get.Support.SupportCaseResponse>>(mapper.Map<IReadOnlyList<Entities.Support.SupportCase>, IReadOnlyList<DTOs.Support.SupportCase>>(await support.GetOrderAsync(orderId, Actor(), IsAdmin(), cancellationToken))));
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

    /// <summary>ShopCases within the authorized order support conversation.</summary>
    /// <param name="shopId">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportShopCases)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Support.SupportCaseResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> ShopCases([FromRoute] Guid shopId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Support.SupportCase>, IReadOnlyList<Responses.Get.Support.SupportCaseResponse>>(mapper.Map<IReadOnlyList<Entities.Support.SupportCase>, IReadOnlyList<DTOs.Support.SupportCase>>(await support.GetShopAsync(shopId, Actor(), cancellationToken))));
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

    /// <summary>Create within the authorized order support conversation.</summary>
    /// <param name="orderId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportOrderCases)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Create([FromRoute] Guid orderId, [FromBody] RequestModels.Post.Support.CreateSupportCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Support.CreateSupportCreateRequest, DTOs.Support.SupportCreateInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>(mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await support.CreateAsync(orderId, requestDto, Actor(), cancellationToken))));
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

    /// <summary>GetCase within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportCase)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetCase([FromRoute] Guid caseId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>(mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await support.GetAsync(caseId, Actor(), IsAdmin(), cancellationToken))));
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

    /// <summary>Reply within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportMessages)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Reply([FromRoute] Guid caseId, [FromBody] RequestModels.Post.Support.ReplySupportMessageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Support.ReplySupportMessageRequest, DTOs.Support.SupportMessageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>(mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await support.ReplyAsync(caseId, requestDto, Actor(), IsAdmin(), cancellationToken))));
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

    /// <summary>SetStatus within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.SupportStatus)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> SetStatus([FromRoute] Guid caseId, [FromBody] RequestModels.Put.Support.SetStatusSupportStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Support.SetStatusSupportStatusRequest, DTOs.Support.SupportStatusInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>(mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await support.SetStatusAsync(caseId, requestDto.Status, Actor(), IsAdmin(), cancellationToken))));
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

    /// <summary>Attach within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="messageId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportAttachments)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SupportPolicy.MaximumFileBytes + 65536)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Attach([FromRoute] Guid caseId, [FromRoute] Guid messageId, [FromForm] SupportAttachmentUpload request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            if (request.File is null)
                throw new ValidationAppException();
            await using var stream = request.File.OpenReadStream();

            return CreateSuccessResponse(mapper.Map<DTOs.Support.SupportCaseDetail, Responses.Get.Support.SupportCaseDetailResponse>(mapper.Map<Entities.Support.SupportCaseDetail, DTOs.Support.SupportCaseDetail>(await support.AttachAsync(caseId, messageId, stream, request.File.ContentType, Actor(), IsAdmin(), cancellationToken))));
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

    /// <summary>Download within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="attachmentId">Bound request input.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Private attachment as an attachment response.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportDownload)]
    [ProducesResponseType(typeof(FileContentResult), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Download([FromRoute] Guid caseId, [FromRoute] Guid attachmentId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var file = await support.DownloadAsync(caseId, attachmentId, Actor(), IsAdmin(), cancellationToken);
            Response.Headers.XContentTypeOptions = "nosniff";

            return File(file.Bytes, file.ContentType, file.FileName);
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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }

    private bool IsAdmin()
    {
        return User.IsInRole(AppRoles.PlatformAdmin);
    }
}
