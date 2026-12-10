using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Provides public category browsing and administrator category management.</summary>
/// <param name="categories">Categories.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Categories)]
public sealed class CategoriesController(ICategoryService categories, IErrorLocalizer localizer, ILogger<CategoriesController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns active categories in display order.</summary>
    /// <param name="cancellationToken">Cancels the category query.</param>
    /// <response code="200">Returns active categories.</response>
    /// <response code="500">The server could not retrieve categories.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Catalog.Category>, IReadOnlyList<Responses.Get.Catalog.CategoryResponse>>(mapper.Map<IReadOnlyList<Entities.Catalog.Category>, IReadOnlyList<DTOs.Catalog.Category>>(await categories.GetAllAsync(cancellationToken))));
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

    /// <summary>Lists active and inactive categories for platform administration.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.CategoryManagement)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllForManagement(CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Catalog.Category>, IReadOnlyList<Responses.Get.Catalog.CategoryResponse>>(mapper.Map<IReadOnlyList<Entities.Catalog.Category>, IReadOnlyList<DTOs.Catalog.Category>>(await categories.GetAllForManagementAsync(cancellationToken))));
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

    /// <summary>Returns one active category by identifier.</summary>
    /// <param name="categoryId">GUID of the category to retrieve.</param>
    /// <param name="cancellationToken">Cancels the category query.</param>
    /// <response code="200">Returns the requested category.</response>
    /// <response code="404">No active category has the supplied identifier.</response>
    /// <response code="500">The server could not retrieve the category.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.CategoryById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid categoryId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>(mapper.Map<Entities.Catalog.Category, DTOs.Catalog.Category>(await categories.GetByIdAsync(categoryId, cancellationToken))));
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

    /// <summary>Creates a category for the catalog.</summary>
    /// <param name="request">The category name, slug, optional parent, visibility, and display order.</param>
    /// <param name="cancellationToken">Cancels the category create request.</param>
    /// <response code="201">The category was created.</response>
    /// <response code="400">The category input or parent is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="409">The category slug is already in use.</response>
    /// <response code="500">The server could not create the category.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.CategoryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] RequestModels.Post.Catalog.CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Catalog.CreateCategoryRequest, DTOs.Catalog.CategoryInput>(request);

            var created = await categories.CreateAsync(requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { categoryId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>(mapper.Map<Entities.Catalog.Category, DTOs.Catalog.Category>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates an existing category.</summary>
    /// <param name="categoryId">GUID of the category to update.</param>
    /// <param name="request">The updated category fields.</param>
    /// <param name="cancellationToken">Cancels the category update request.</param>
    /// <response code="200">The category was updated.</response>
    /// <response code="400">The category input or parent is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">The category does not exist.</response>
    /// <response code="409">The category slug is already in use.</response>
    /// <response code="500">The server could not update the category.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.CategoryById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid categoryId, [FromBody] RequestModels.Put.Catalog.UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Catalog.UpdateCategoryRequest, DTOs.Catalog.CategoryInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>(mapper.Map<Entities.Catalog.Category, DTOs.Catalog.Category>(await categories.UpdateAsync(categoryId, requestDto, GetActorId(), cancellationToken))));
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

    /// <summary>Activates or deactivates an existing category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.CategoryActivation)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActivation([FromRoute] Guid categoryId, [FromBody] RequestModels.Put.Catalog.SetActivationCategoryActivationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Catalog.SetActivationCategoryActivationRequest, DTOs.Catalog.CategoryActivationInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>(mapper.Map<Entities.Catalog.Category, DTOs.Catalog.Category>(await categories.SetActivationAsync(categoryId, requestDto.IsActive, GetActorId(), cancellationToken))));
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

    /// <summary>Restores a soft-deleted category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.CategoryRestore)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore([FromRoute] Guid categoryId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Category, Responses.Get.Catalog.CategoryResponse>(mapper.Map<Entities.Catalog.Category, DTOs.Catalog.Category>(await categories.RestoreAsync(categoryId, GetActorId(), cancellationToken))));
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

    /// <summary>Soft-deletes a category without removing historical data.</summary>
    /// <param name="categoryId">GUID of the category to deactivate.</param>
    /// <param name="cancellationToken">Cancels the category delete request.</param>
    /// <response code="200">The category was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="404">The category does not exist.</response>
    /// <response code="500">The server could not delete the category.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpDelete(ApiRoutes.CategoryById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid categoryId, CancellationToken cancellationToken)
    {
        try
        {
            await categories.DeleteAsync(categoryId, GetActorId(), cancellationToken);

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
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
