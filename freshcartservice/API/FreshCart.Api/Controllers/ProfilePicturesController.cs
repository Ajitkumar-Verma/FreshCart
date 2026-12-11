using FreshCart.Common.Constants;
using FreshCart.Api.Requests;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages the signed-in account's private profile picture.</summary>
/// <param name="pictures">Pictures.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Account + "/" + ApiRoutes.AccountProfilePicture)]
public sealed class ProfilePicturesController(IProfilePictureService pictures, IErrorLocalizer localizer, ILogger<ProfilePicturesController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Downloads the current account's JPEG or PNG profile picture.</summary>
    /// <param name="cancellationToken">Cancels the download.</param>
    /// <response code="200">The private picture bytes.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">No picture is available for this account.</response>
    /// <response code="500">The picture could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        try
        {
            var picture = await pictures.GetAsync(GetActorId(), cancellationToken);
            Response.Headers.CacheControl = HttpResponsePolicy.NoStore;
            Response.Headers.XContentTypeOptions = HttpResponsePolicy.NoSniff;

            return File(picture.Content, picture.ContentType);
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

    /// <summary>Uploads a replacement JPEG or PNG for the current account.</summary>
    /// <param name="request">The multipart image file, up to two megabytes.</param>
    /// <param name="cancellationToken">Cancels the upload.</param>
    /// <response code="200">The picture was saved.</response>
    /// <response code="400">The file type, size or contents are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The account is unavailable.</response>
    /// <response code="500">The picture could not be saved.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(ProfilePicturePolicy.MaximumRequestBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = ProfilePicturePolicy.MaximumRequestBytes)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Upload([FromForm] ProfilePictureUpload request, CancellationToken cancellationToken)
    {
        try
        {
            await using var content = request.File.OpenReadStream();
            await pictures.SetAsync(GetActorId(), content, request.File.ContentType, cancellationToken);

            return CreateSuccessResponse(true);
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

    /// <summary>Removes the current account's picture.</summary>
    /// <param name="cancellationToken">Cancels the removal.</param>
    /// <response code="200">The picture was removed or was already absent.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The account is unavailable.</response>
    /// <response code="500">The picture could not be removed.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Remove(CancellationToken cancellationToken)
    {
        try
        {
            await pictures.RemoveAsync(GetActorId(), cancellationToken);

            return CreateSuccessResponse(true);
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
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
