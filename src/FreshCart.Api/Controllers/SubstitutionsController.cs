using FreshCart.Common.Contracts;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Orders;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
[ApiController, Authorize]
[Route("api/shipments/{shopOrderId:guid}/substitutions")]
public sealed class SubstitutionsController(IOrderService orders, IErrorLocalizer localizer, ILogger<SubstitutionsController> logger) : ApiControllerBase(localizer, logger)
{
    [HttpGet]
    public async Task<IActionResult> Get(Guid shopOrderId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(await orders.GetSubstitutionsAsync(shopOrderId, Actor(), cancellationToken));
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
    public async Task<IActionResult> Propose(Guid shopOrderId, SubstitutionProposalRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.ProposeSubstitutionAsync(shopOrderId, request, Actor(), cancellationToken);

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

    [HttpPut("{proposalId:guid}/decision")]
    public async Task<IActionResult> Decide(Guid shopOrderId, Guid proposalId, SubstitutionDecisionRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await orders.DecideSubstitutionAsync(shopOrderId, proposalId, request.Approve, Actor(), cancellationToken);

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
