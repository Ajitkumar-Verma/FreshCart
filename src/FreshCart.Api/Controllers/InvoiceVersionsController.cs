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
[ApiController, Authorize]
[Route(ApiRoutes.InvoiceVersionPdf)]
public sealed class InvoiceVersionsController(IOrderDocumentService documents, IErrorLocalizer localizer, ILogger<InvoiceVersionsController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Downloads an immutable invoice version.</summary>
    /// <param name="orderId">Owned order or administrator scope.</param>
    /// <param name="revisionNumber">Zero for original, otherwise the revision number.</param>
    /// <param name="cancellationToken">Request cancellation.</param>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromRoute] Guid orderId, [FromRoute] int revisionNumber, CancellationToken cancellationToken)
    {
        try
        {
            if (!Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var actor))
                throw new UnauthorizedAppException();
            var pdf = await documents.GetVersionPdfAsync(orderId, revisionNumber, actor, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);

            return File(pdf.Content, "application/pdf", pdf.FileName);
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
