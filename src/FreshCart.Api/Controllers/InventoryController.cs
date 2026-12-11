using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.IService.Inventory;
using FreshCart.Common.Localization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages shop branch stock levels and movement records.</summary>
/// <param name="inventory">Inventory.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
[Route(ApiRoutes.ShopInventory)]
public sealed class InventoryController(IInventoryService inventory, IErrorLocalizer localizer, ILogger<InventoryController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Sets the selected stock row threshold for active low-stock alerts.</summary>
    /// <param name="shopId">Authorized shop.</param>
    /// <param name="inventoryId">Stock row belonging to the selected shop.</param>
    /// <param name="request">Non-negative reorder level.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Updated inventory row.</response>
    /// <response code="400">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="401">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="403">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="404">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <response code="500">Request invalid, unavailable, unauthorized or could not be processed.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.InventoryReorderLevel)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Inventory.InventoryItemResponse>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> SetReorderLevel([FromRoute] Guid shopId, [FromRoute] Guid inventoryId, [FromBody] PutDTOs.Inventory.SetReorderLevelRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Inventory.SetReorderLevelRequest, DTOs.Inventory.ReorderLevelInput>(request);

            var serviceResult = await inventory.SetReorderLevelAsync(shopId, inventoryId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Inventory.InventoryItem, DTOs.Inventory.InventoryItem>(serviceResult);
            var response = mapper.Map<DTOs.Inventory.InventoryItem, ResponseDTOs.Get.Inventory.InventoryItemResponse>(details);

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

    /// <summary>Lists current inventory for a shop's branches.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns inventory rows.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the shop.</response>
    /// <response code="500">The inventory could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Inventory.InventoryItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByShop([FromRoute] Guid shopId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await inventory.GetByShopAsync(shopId, GetActorId(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Inventory.InventoryItem>, IReadOnlyList<DTOs.Inventory.InventoryItem>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Inventory.InventoryItem>, IReadOnlyList<ResponseDTOs.Get.Inventory.InventoryItemResponse>>(details);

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

    /// <summary>Lists stock rows at or below their configured reorder levels.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns low-stock inventory rows.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the shop.</response>
    /// <response code="500">The low-stock list could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopInventoryLowStock)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Inventory.InventoryItemResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetLowStock([FromRoute] Guid shopId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await inventory.GetLowStockAsync(shopId, GetActorId(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Inventory.InventoryItem>, IReadOnlyList<DTOs.Inventory.InventoryItem>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Inventory.InventoryItem>, IReadOnlyList<ResponseDTOs.Get.Inventory.InventoryItemResponse>>(details);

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

    /// <summary>Creates an empty stock row for a branch and product variant.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Inventory row created.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the shop.</response>
    /// <response code="404">The branch or variant does not exist in this shop.</response>
    /// <response code="409">Inventory already exists for this branch and variant.</response>
    /// <response code="500">The inventory row could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.InventoryCreateForVariant)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Inventory.InventoryItemResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromRoute] PostDTOs.Inventory.InventoryCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Inventory.InventoryCreateRequest, DTOs.Inventory.InventoryCreateInput>(request);

            var created = await inventory.CreateAsync(routeInput.ShopId, routeInput.BranchId, routeInput.ProductVariantId, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Inventory.InventoryItem, ResponseDTOs.Get.Inventory.InventoryItemResponse>(mapper.Map<Entities.Inventory.InventoryItem, DTOs.Inventory.InventoryItem>(created)), StatusCodes.Status201Created));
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

    /// <summary>Applies a signed stock adjustment and records a stock movement; stock cannot fall below zero.</summary>
    /// <param name="shopId">Owning shop GUID.</param>
    /// <param name="inventoryId">Inventory row GUID.</param>
    /// <param name="request">Positive stock change, reason, and optional notes.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Stock and movement were updated.</response>
    /// <response code="400">The adjustment is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the shop.</response>
    /// <response code="404">Inventory was not found in the shop.</response>
    /// <response code="409">The adjustment conflicts with the current stock.</response>
    /// <response code="500">The stock could not be adjusted.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.ShopInventoryAdjust)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Inventory.InventoryItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Adjust([FromRoute] Guid shopId, [FromRoute] Guid inventoryId, [FromBody] PostDTOs.Inventory.AdjustInventoryRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Inventory.AdjustInventoryRequest, DTOs.Inventory.InventoryAdjustmentInput>(request);

            var serviceResult = await inventory.AdjustAsync(shopId, inventoryId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Inventory.InventoryItem, DTOs.Inventory.InventoryItem>(serviceResult);
            var response = mapper.Map<DTOs.Inventory.InventoryItem, ResponseDTOs.Get.Inventory.InventoryItemResponse>(details);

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

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
