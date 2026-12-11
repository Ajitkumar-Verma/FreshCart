using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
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
    /// <param name="cancellationToken">Request cancellation token.</param>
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
    public async Task<IActionResult> Get([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await documents.GetAsync(orderId, ActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            var details = mapper.Map<Entities.Orders.OrderDocument, DTOs.Orders.OrderDocument>(serviceResult);
            var response = mapper.Map<DTOs.Orders.OrderDocument, ResponseDTOs.Get.Orders.OrderDocumentResponse>(details);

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

    /// <summary>Downloads a printable PDF purchase invoice.</summary>
    /// <param name="orderId">Order identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">PDF attachment.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The order is missing or inaccessible.</response>
    /// <response code="500">The PDF could not be generated.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderInvoicePdf)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, HttpResponsePolicy.PdfContentType)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Download([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            var pdf = await documents.GetPdfAsync(orderId, ActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return File(pdf.Content, HttpResponsePolicy.PdfContentType, pdf.FileName);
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
