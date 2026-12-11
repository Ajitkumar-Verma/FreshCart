using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;

/// <summary>Handles authorized shop proposals and customer substitution decisions.</summary>
/// <param name="orders">Order workflow service.</param>
/// <param name="localizer">Localized application messages.</param>
/// <param name="logger">Controller error logger.</param>
/// <param name="mapper">Explicit request and response mapper.</param>
[ApiController, Authorize]
[Route(ApiRoutes.Substitutions)]
public sealed class SubstitutionsController(IOrderService orders, IErrorLocalizer localizer, ILogger<SubstitutionsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Gets the substitutions visible to the current order participant.</summary>
    /// <param name="shopOrderId">Shop order whose proposals are requested.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The authorized substitution proposals in the standard response envelope.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.SubstitutionProposalResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Get([FromRoute] Guid shopOrderId, CancellationToken cancellationToken)
    {
        try
        {
            var proposals = await orders.GetSubstitutionsAsync(shopOrderId, Actor(), cancellationToken);
            var proposalDetails = mapper.Map<IReadOnlyList<Entities.Orders.SubstitutionProposal>, IReadOnlyList<DTOs.Orders.SubstitutionProposal>>(proposals);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.SubstitutionProposal>, IReadOnlyList<ResponseDTOs.Get.Orders.SubstitutionProposalResponse>>(proposalDetails);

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

    /// <summary>Creates a replacement proposal for an authorized shop order.</summary>
    /// <param name="shopOrderId">Shop order containing the item being replaced.</param>
    /// <param name="request">Replacement item, quantity and explanation.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>Confirmation that the proposal was recorded.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Propose([FromRoute] Guid shopOrderId, [FromBody] PostDTOs.Orders.ProposeSubstitutionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.ProposeSubstitutionAsync(shopOrderId, mapper.Map<PostDTOs.Orders.ProposeSubstitutionRequest, DTOs.Orders.SubstitutionProposalInput>(request), Actor(), cancellationToken);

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

    /// <summary>Records the purchaser's approval or rejection of a replacement proposal.</summary>
    /// <param name="shopOrderId">Shop order containing the proposal.</param>
    /// <param name="proposalId">Proposal being decided.</param>
    /// <param name="request">Customer approval or rejection.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>Confirmation that the decision and its authorized order changes were recorded.</returns>
    [HttpPut(ApiRoutes.SubstitutionDecision)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Decide([FromRoute] Guid shopOrderId, [FromRoute] Guid proposalId, [FromBody] PutDTOs.Orders.DecideSubstitutionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.DecideSubstitutionAsync(shopOrderId, proposalId, mapper.Map<PutDTOs.Orders.DecideSubstitutionRequest, DTOs.Orders.SubstitutionDecisionInput>(request).Approve, Actor(), cancellationToken);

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

    private Guid Actor()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.Subject), out var id) ? id : throw new UnauthorizedAppException();
    }
}
