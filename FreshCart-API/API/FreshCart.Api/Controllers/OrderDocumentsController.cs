using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Returns purchase documents for the order owner or a platform administrator.</summary>
/// <param name="documents">Documents.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Orders)]
public sealed class OrderDocumentsController(IOrderDocumentService documents, IErrorLocalizer localizer, ILogger<OrderDocumentsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Gets immutable checkout details and current payment and shipment status.</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <response code="200">Purchase document including the order timeline.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The order is missing or inaccessible.</response>
    /// <response code="500">The document could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderInvoice)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderDocumentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromRoute] Guid orderId)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await documents.GetAsync(orderId, ActorId(), User.IsInRole(AppRoles.PlatformAdmin));
            var response = mapper.Map<DTOs.Orders.OrderDocument, ResponseDTOs.Get.Orders.OrderDocumentResponse>(serviceResult);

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

    /// <summary>Gets the printable PDF purchase invoice as JSON with Base64 content.</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <response code="200">JSON with the Base64 PDF, its file name and content type.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The order is missing or inaccessible.</response>
    /// <response code="500">The PDF could not be generated.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderInvoicePdf)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Files.FileContentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Download([FromRoute] Guid orderId)
    {
        try
        {
            var pdf = await documents.GetPdfAsync(orderId, ActorId(), User.IsInRole(AppRoles.PlatformAdmin));
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<DTOs.Files.FileContent, ResponseDTOs.Get.Files.FileContentResponse>(pdf));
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

    private Guid ActorId()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
