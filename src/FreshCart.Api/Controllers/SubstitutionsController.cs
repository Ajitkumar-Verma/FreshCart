using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
[ApiController, Authorize]
[Route(ApiRoutes.Substitutions)]
public sealed class SubstitutionsController(IOrderService orders, IErrorLocalizer localizer, ILogger<SubstitutionsController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Orders.SubstitutionProposalResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromRoute] Guid shopOrderId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Orders.SubstitutionProposal>, IReadOnlyList<Responses.Get.Orders.SubstitutionProposalResponse>>(mapper.Map<IReadOnlyList<Entities.Orders.SubstitutionProposal>, IReadOnlyList<DTOs.Orders.SubstitutionProposal>>(await orders.GetSubstitutionsAsync(shopOrderId, Actor(), cancellationToken))));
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

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Propose([FromRoute] Guid shopOrderId, [FromBody] RequestModels.Post.Orders.ProposeSubstitutionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.ProposeSubstitutionAsync(shopOrderId, mapper.Map<RequestModels.Post.Orders.ProposeSubstitutionRequest, DTOs.Orders.SubstitutionProposalInput>(request), Actor(), cancellationToken);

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

    [HttpPut(ApiRoutes.SubstitutionDecision)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Decide([FromRoute] Guid shopOrderId, [FromRoute] Guid proposalId, [FromBody] RequestModels.Put.Orders.DecideSubstitutionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.DecideSubstitutionAsync(shopOrderId, proposalId, mapper.Map<RequestModels.Put.Orders.DecideSubstitutionRequest, DTOs.Orders.SubstitutionDecisionInput>(request).Approve, Actor(), cancellationToken);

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
