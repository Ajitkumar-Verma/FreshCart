using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using PostDTOs = FreshCart.Common.Requests.Post;
using ResponseDTOs = FreshCart.Common.Responses;
using FreshCart.Common.Constants;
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
/// <param name="mapper">Maps the upload request to the service file and the file to the JSON response.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Account + "/" + ApiRoutes.AccountProfilePicture)]
public sealed class ProfilePicturesController(IProfilePictureService pictures, IErrorLocalizer localizer, ILogger<ProfilePicturesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns the current account's JPEG or PNG profile picture as a JSON file (name, content type, size and Base64 content).</summary>
    /// <response code="200">The private picture inside the JSON envelope.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">No picture is available for this account.</response>
    /// <response code="500">The picture could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Files.FileContentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get()
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var picture = await pictures.GetAsync(GetActorId());
            var response = mapper.Map<DTOs.Files.FileContent, ResponseDTOs.Get.Files.FileContentResponse>(picture);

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

    /// <summary>Uploads a replacement JPEG or PNG for the current account.</summary>
    /// <param name="request">The JPEG or PNG as a file name, content type and Base64 content, up to two megabytes once decoded.</param>
    /// <response code="200">The picture was saved.</response>
    /// <response code="400">The file type, size or contents are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The account is unavailable.</response>
    /// <response code="500">The picture could not be saved.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [Consumes("application/json")]
    [RequestSizeLimit(ProfilePicturePolicy.MaximumRequestBytes)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Upload([FromBody] PostDTOs.Files.FileUploadRequest request)
    {
        try
        {
            var file = mapper.Map<PostDTOs.Files.FileUploadRequest, DTOs.Files.FileContent>(request);

            await pictures.SetAsync(GetActorId(), file);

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

    /// <summary>Removes the current account's picture.</summary>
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
    public async Task<IActionResult> Remove()
    {
        try
        {
            await pictures.RemoveAsync(GetActorId());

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
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
