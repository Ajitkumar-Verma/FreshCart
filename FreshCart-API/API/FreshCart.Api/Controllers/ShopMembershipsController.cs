using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using ResponseDTOs = FreshCart.Common.Responses;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Validation;
using FreshCart.IService.Marketplace;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages staff assigned to a shop.</summary>
/// <param name="memberships">Memberships.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
[Route(ApiRoutes.ShopMemberships)]
public sealed class ShopMembershipsController(IShopMembershipService memberships, IErrorLocalizer localizer, ILogger<ShopMembershipsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Finds existing active accounts by name or email for adding to this shop's team.</summary>
    /// <param name="shopId">Shop whose owner, manager or administrator is searching.</param>
    /// <param name="request">Two to 160 characters of a name, email or exact account ID; empty queries return no results.</param>
    /// <response code="200">Up to 20 matching account names and emails, excluding the owner and existing members.</response>
    /// <response code="400">The search query is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Shop membership management access is required.</response>
    /// <response code="500">Accounts could not be searched.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopMemberCandidates)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SearchCandidates([FromRoute] Guid shopId, [FromQuery] GetDTOs.Validation.SearchCandidatesRequest request)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchCandidatesRequest, DTOs.Validation.LookupInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await memberships.SearchCandidatesAsync(shopId, requestDto.Query, GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopMemberCandidate>, IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopMemberCandidateResponse>>(serviceResult);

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

    /// <summary>Lists active shop memberships.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <response code="200">Returns active memberships.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only the shop owner, a shop manager, or platform admin can manage staff.</response>
    /// <response code="500">Memberships could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetByShop([FromRoute] Guid shopId)
    {
        try
        {
            var serviceResult = await memberships.GetByShopAsync(shopId, GetActorId());
            var response = mapper.Map<IReadOnlyList<DTOs.Marketplace.ShopMembership>, IReadOnlyList<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>>(serviceResult);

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

    /// <summary>Adds a user as a shop staff member.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="request">User GUID and either Staff or Manager role.</param>
    /// <response code="201">Membership created.</response>
    /// <response code="400">Role or user is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only the shop owner, a shop manager, or platform admin can manage staff.</response>
    /// <response code="409">The user is already assigned to this shop.</response>
    /// <response code="500">Membership could not be created.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Add([FromRoute] Guid shopId, [FromBody] PostDTOs.Marketplace.AddShopMembershipRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Marketplace.AddShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>(request);

            var created = await memberships.AddAsync(shopId, requestDto, GetActorId());

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Marketplace.ShopMembership, ResponseDTOs.Get.Marketplace.ShopMembershipResponse>(created), StatusCodes.Status201Created));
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

    /// <summary>Changes the role of one shop member.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="membershipId">Membership GUID.</param>
    /// <param name="request">New Staff or Manager role.</param>
    /// <response code="200">Membership updated.</response>
    /// <response code="400">Role is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only the shop owner, a shop manager, or platform admin can manage staff.</response>
    /// <response code="404">Membership does not exist.</response>
    /// <response code="500">Membership could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ShopMembershipById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid shopId, [FromRoute] Guid membershipId, [FromBody] PutDTOs.Marketplace.UpdateShopMembershipRequest request)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Marketplace.UpdateShopMembershipRequest, DTOs.Marketplace.ShopMembershipInput>(request);

            var serviceResult = await memberships.UpdateAsync(shopId, membershipId, requestDto, GetActorId());
            var response = mapper.Map<DTOs.Marketplace.ShopMembership, ResponseDTOs.Get.Marketplace.ShopMembershipResponse>(serviceResult);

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

    /// <summary>Deactivates a shop member while preserving its audit history.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <response code="200">Membership deactivated.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only the shop owner, a shop manager, or platform admin can manage staff.</response>
    /// <response code="404">Membership does not exist.</response>
    /// <response code="500">Membership could not be deactivated.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.ShopMembershipById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Marketplace.DeleteShopMembershipRequest request)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Marketplace.DeleteShopMembershipRequest, DTOs.Marketplace.DeleteShopMembershipInput>(request);

            await memberships.DeleteAsync(routeInput.ShopId, routeInput.MembershipId, GetActorId());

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

    /// <summary>Pages the active shop memberships with server-side search and sorting.</summary>
    /// <param name="shopId">Shop GUID.</param>
    /// <param name="request">page (from 1), pageSize (1 to 100), query (name, email or shop role), sort (name, email, role, access) and direction (asc or desc).</param>
    /// <response code="200">Returns one page of active memberships with the total number of matches.</response>
    /// <response code="400">The page, page size, query, sort, direction or a filter is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only the shop owner, a shop manager, or platform admin can manage staff.</response>
    /// <response code="500">Memberships could not be read.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ShopMembershipPage)]
    [ProducesResponseType(typeof(ApiResponse<PageResult<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPage([FromRoute] Guid shopId, [FromQuery] SortablePageRequest request)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await memberships.GetPageAsync(shopId, request, GetActorId());

            return CreateSuccessResponse(mapper.Map<PageResult<DTOs.Marketplace.ShopMembership>, PageResult<ResponseDTOs.Get.Marketplace.ShopMembershipResponse>>(serviceResult));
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
