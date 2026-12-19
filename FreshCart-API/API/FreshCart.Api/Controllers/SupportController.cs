using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using System.Security.Claims;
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
public sealed class SupportController(ISupportService support, IErrorLocalizer localizer, ILogger<SupportController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>OrderCases within the authorized order support conversation.</summary>
    /// <param name="orderId">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportOrderCases)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Support.SupportCaseResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> OrderCases([FromRoute] Guid orderId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.GetOrderAsync(orderId, Actor(), IsAdmin());
            var response = mapper.Map<IReadOnlyList<DTOs.Support.SupportCase>, IReadOnlyList<ResponseDTOs.Get.Support.SupportCaseResponse>>(details);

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

    /// <summary>ShopCases within the authorized order support conversation.</summary>
    /// <param name="shopId">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportShopCases)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Support.SupportCaseResponse>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> ShopCases([FromRoute] Guid shopId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.GetShopAsync(shopId, Actor());
            var response = mapper.Map<IReadOnlyList<DTOs.Support.SupportCase>, IReadOnlyList<ResponseDTOs.Get.Support.SupportCaseResponse>>(details);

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

    /// <summary>Create within the authorized order support conversation.</summary>
    /// <param name="orderId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportOrderCases)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Create([FromRoute] Guid orderId, [FromBody] PostDTOs.Support.CreateSupportRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Support.CreateSupportRequest, DTOs.Support.SupportCreateInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.CreateAsync(orderId, requestDto, Actor());
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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

    /// <summary>GetCase within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportCase)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetCase([FromRoute] Guid caseId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.GetAsync(caseId, Actor(), IsAdmin());
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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

    /// <summary>Reply within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportMessages)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Reply([FromRoute] Guid caseId, [FromBody] PostDTOs.Support.ReplySupportRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Support.ReplySupportRequest, DTOs.Support.SupportMessageInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.ReplyAsync(caseId, requestDto, Actor(), IsAdmin());
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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

    /// <summary>SetStatus within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.SupportStatus)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> SetStatus([FromRoute] Guid caseId, [FromBody] PutDTOs.Support.SetSupportStatusRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Support.SetSupportStatusRequest, DTOs.Support.SupportStatusInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var details = await support.SetStatusAsync(caseId, requestDto.Status, Actor(), IsAdmin());
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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

    /// <summary>Attach within the authorized order support conversation.</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="messageId">Bound request input.</param>
    /// <param name="request">Bound request input.</param>
    /// <response code="200">The authorized support result.</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.SupportAttachments)]
    [Consumes("application/json")]
    [RequestSizeLimit(SupportPolicy.MaximumRequestBytes)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Support.SupportCaseDetailResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Attach([FromRoute] Guid caseId, [FromRoute] Guid messageId, [FromBody] PostDTOs.Files.FileUploadRequest request)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var file = mapper.Map<PostDTOs.Files.FileUploadRequest, DTOs.Files.FileContent>(request);

            var details = await support.AttachAsync(caseId, messageId, file, Actor(), IsAdmin());
            var response = mapper.Map<DTOs.Support.SupportCaseDetail, ResponseDTOs.Get.Support.SupportCaseDetailResponse>(details);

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

    /// <summary>Returns an attachment of the authorized order support conversation as a JSON file (name, content type, size and Base64 content).</summary>
    /// <param name="caseId">Bound request input.</param>
    /// <param name="attachmentId">Bound request input.</param>
    /// <response code="200">The private attachment as a JSON file (name, content type, size and Base64 content).</response>
    /// <response code="400">Input, permission, case state or server failure.</response>
    /// <response code="401">Input, permission, case state or server failure.</response>
    /// <response code="403">Input, permission, case state or server failure.</response>
    /// <response code="404">Input, permission, case state or server failure.</response>
    /// <response code="409">Input, permission, case state or server failure.</response>
    /// <response code="500">Input, permission, case state or server failure.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.SupportDownload)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Files.FileContentResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 409)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> Download([FromRoute] Guid caseId, [FromRoute] Guid attachmentId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            var file = await support.DownloadAsync(caseId, attachmentId, Actor(), IsAdmin());
            var response = mapper.Map<DTOs.Files.FileContent, ResponseDTOs.Get.Files.FileContentResponse>(file);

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }

    private bool IsAdmin()
    {
        return User.IsInRole(AppRoles.PlatformAdmin);
    }
}
