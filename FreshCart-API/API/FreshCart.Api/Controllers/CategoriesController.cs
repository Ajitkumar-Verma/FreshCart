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
public sealed class CategoriesController(ICategoryService categories, IErrorLocalizer localizer, ILogger<CategoriesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Returns active categories in display order.</summary>
    /// <response code="200">Returns active categories.</response>
    /// <response code="500">The server could not retrieve categories.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var serviceResult = await categories.GetAllAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.Category>, IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>(serviceResult);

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

    /// <summary>Lists active and inactive categories for platform administration.</summary>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.CategoryManagement)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllForManagement()
    {
        try
        {
            var serviceResult = await categories.GetAllForManagementAsync();
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.Category>, IReadOnlyList<ResponseDTOs.Get.Catalog.CategoryResponse>>(serviceResult);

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

    /// <summary>Pages active and inactive categories for platform administration with server-side search and sorting.</summary>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name or slug), sort (name, slug, order, status) and direction (asc or desc).</param>
    /// <response code="200">Returns one page of categories with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort or direction is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">The server could not retrieve categories.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.CategoryManagementPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Catalog.CategoryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManagementPage([FromQuery] SortablePageRequest request)
    {
        try
        {
            var serviceResult = await categories.GetManagementPageAsync(request);

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Catalog.Category>, PageResult<ResponseDTOs.Get.Catalog.CategoryResponse>>(serviceResult));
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
    /// <response code="200">Returns the requested category.</response>
    /// <response code="404">No active category has the supplied identifier.</response>
    /// <response code="500">The server could not retrieve the category.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet(ApiRoutes.CategoryById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid categoryId)
    {
        try
        {
            var serviceResult = await categories.GetByIdAsync(categoryId);
            var response = mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(serviceResult);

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

    /// <summary>Creates a category for the catalog.</summary>
    /// <param name="request">The category name, slug, optional parent, visibility, and display order.</param>
    /// <response code="201">The category was created.</response>
    /// <response code="400">The category input or parent is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller is not a platform administrator.</response>
    /// <response code="409">The category slug is already in use.</response>
    /// <response code="500">The server could not create the category.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.CategoryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] PostDTOs.Catalog.CreateCategoryRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Catalog.CreateCategoryRequest, DTOs.Catalog.CategoryInput>(request);

            var created = await categories.CreateAsync(requestDto, GetActorId());

            return CreatedAtAction(nameof(GetById), new { categoryId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(created), StatusCodes.Status201Created));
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
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid categoryId, [FromBody] PutDTOs.Catalog.UpdateCategoryRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Catalog.UpdateCategoryRequest, DTOs.Catalog.CategoryInput>(request);

            var serviceResult = await categories.UpdateAsync(categoryId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(serviceResult);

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

    /// <summary>Activates or deactivates an existing category.</summary>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.CategoryActivation)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetActivation([FromRoute] Guid categoryId, [FromBody] PutDTOs.Catalog.SetCategoryActivationRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Catalog.SetCategoryActivationRequest, DTOs.Catalog.CategoryActivationInput>(request);

            var serviceResult = await categories.SetActivationAsync(categoryId, requestDto.IsActive, GetActorId());
            var response = mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(serviceResult);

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

    /// <summary>Restores a soft-deleted category.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.CategoryRestore)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.CategoryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore([FromRoute] PutDTOs.Catalog.RestoreCategoryRequest request)
    {
        try
        {
            var routeInput = mapper.Map<PutDTOs.Catalog.RestoreCategoryRequest, DTOs.Catalog.RestoreCategoryInput>(request);

            var serviceResult = await categories.RestoreAsync(routeInput.CategoryId, GetActorId());
            var response = mapper.Map<DTOs.Catalog.Category, ResponseDTOs.Get.Catalog.CategoryResponse>(serviceResult);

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

    /// <summary>Soft-deletes a category without removing historical data.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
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
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Catalog.DeleteCategoryRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Catalog.DeleteCategoryRequest, DTOs.Catalog.DeleteCategoryInput>(request);

            await categories.DeleteAsync(routeInput.CategoryId, GetActorId());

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
