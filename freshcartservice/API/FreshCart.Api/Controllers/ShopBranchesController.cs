using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Marketplace;
using FreshCart.IService.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages shop locations and exposes active approved branches for delivery selection.</summary>
/// <param name="branches">Branches.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.ShopBranches)]
public sealed class ShopBranchesController(IShopBranchService branches, IErrorLocalizer localizer, ILogger<ShopBranchesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists active branches for an approved shop.</summary>
    /// <param name="shopId">GUID of the shop.</param>
    /// <param name="cancellationToken">Cancels the branch query.</param>
    /// <response code="200">Returns active public branches.</response>
    /// <response code="500">The server could not retrieve branches.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopBranchResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPublic([FromRoute] Guid shopId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await branches.GetPublicAsync(shopId, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Marketplace.ShopBranch>, IReadOnlyList<DTOs.Marketplace.ShopBranch>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopBranch>, IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopBranchResponse>>(details);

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

    /// <summary>Gets a branch for a user who manages its shop.</summary>
    /// <param name="shopId">GUID of the shop.</param>
    /// <param name="branchId">GUID of the branch.</param>
    /// <param name="cancellationToken">Cancels the branch query.</param>
    /// <response code="200">Returns the branch.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The branch does not exist.</response>
    /// <response code="500">The server could not retrieve the branch.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.ShopBranchById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopBranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid shopId, [FromRoute] Guid branchId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await branches.GetByIdAsync(shopId, branchId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Marketplace.ShopBranch, DTOs.Marketplace.ShopBranch>(serviceResult);
            var response = mapper.Map<DTOs.Marketplace.ShopBranch, ResponseDTOs.Get.Marketplace.ShopBranchResponse>(details);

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

    /// <summary>Creates a branch in a shop managed by the caller.</summary>
    /// <param name="shopId">GUID of the shop receiving the branch.</param>
    /// <param name="request">Branch name, address, postal code, and optional coordinates.</param>
    /// <param name="cancellationToken">Cancels branch creation.</param>
    /// <response code="201">The branch was created.</response>
    /// <response code="400">The branch fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="500">The server could not create the branch.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopBranchResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromRoute] Guid shopId, [FromBody] PostDTOs.Marketplace.CreateShopBranchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Marketplace.CreateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>(request);

            var created = await branches.CreateAsync(shopId, requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { shopId, branchId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.ShopBranch, ResponseDTOs.Get.Marketplace.ShopBranchResponse>(mapper.Map<Entities.Marketplace.ShopBranch, DTOs.Marketplace.ShopBranch>(created)), StatusCodes.Status201Created));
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

    /// <summary>Updates a branch managed by the caller.</summary>
    /// <param name="shopId">GUID of the shop.</param>
    /// <param name="branchId">GUID of the branch.</param>
    /// <param name="request">Updated branch fields.</param>
    /// <param name="cancellationToken">Cancels the update.</param>
    /// <response code="200">The branch was updated.</response>
    /// <response code="400">The branch fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The branch does not exist.</response>
    /// <response code="500">The server could not update the branch.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ShopBranchById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopBranchResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid shopId, [FromRoute] Guid branchId, [FromBody] PutDTOs.Marketplace.UpdateShopBranchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.UpdateShopBranchRequest, DTOs.Marketplace.ShopBranchInput>(request);

            var serviceResult = await branches.UpdateAsync(shopId, branchId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Marketplace.ShopBranch, DTOs.Marketplace.ShopBranch>(serviceResult);
            var response = mapper.Map<DTOs.Marketplace.ShopBranch, ResponseDTOs.Get.Marketplace.ShopBranchResponse>(details);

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

    /// <summary>Soft-deletes a branch to preserve inventory and order history.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels deletion.</param>
    /// <response code="200">The branch was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this shop.</response>
    /// <response code="404">The branch does not exist.</response>
    /// <response code="500">The server could not delete the branch.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpDelete(ApiRoutes.ShopBranchById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Marketplace.DeleteShopBranchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Marketplace.DeleteShopBranchRequest, DTOs.Marketplace.DeleteShopBranchInput>(request);

            await branches.DeleteAsync(routeInput.ShopId, routeInput.BranchId, GetActorId(), cancellationToken);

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
