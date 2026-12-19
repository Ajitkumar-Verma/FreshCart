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
/// <summary>Provides owner-authorized archived invoice PDFs.</summary>
/// <param name="documents">Documents.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit response contracts.</param>
[ApiController, Authorize]
[Route(ApiRoutes.InvoiceVersionPdf)]
public sealed class InvoiceVersionsController(IOrderDocumentService documents, IErrorLocalizer localizer, ILogger<InvoiceVersionsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Gets an immutable invoice version as JSON with Base64 PDF content.</summary>
    /// <param name="orderId">Owned order or administrator scope.</param>
    /// <param name="revisionNumber">Zero for original, otherwise the revision number.</param>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Files.FileContentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromRoute] Guid orderId, [FromRoute] int revisionNumber)
    {
        try
        {
            if (!Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var actor))
                throw new UnauthorizedAppException();
            var pdf = await documents.GetVersionPdfAsync(orderId, revisionNumber, actor, User.IsInRole(AppRoles.PlatformAdmin));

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
}
