using System.Security.Claims;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FreshCart.Api.Controllers;
/// <summary>Provides owned email verification and immediate session revocation.</summary>
/// <param name="accounts">Accounts.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
[ApiController]
[Authorize]
public sealed class AccountSecurityController(IAccountSecurityService accounts, IErrorLocalizer localizer, ILogger<AccountSecurityController> logger) : ApiControllerBase(localizer, logger)
{
    /// <summary>Reads current email verification status.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.EmailVerification)]
    [ProducesResponseType(typeof(ApiResponse<EmailVerificationStatus>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> Verification(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await accounts.GetVerificationAsync(Actor(), cancellationToken));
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

    /// <summary>Sends a bounded, expiring email verification link.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [HttpPost(ApiRoutes.EmailVerificationSend)]
    [ProducesResponseType(typeof(ApiResponse<VerificationSendResult>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> SendVerification(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.SendVerificationAsync(Actor(), cancellationToken);

            return CreateSuccessResponse(new VerificationSendResult { Sent = true });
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

    /// <summary>Confirms the current email once using the unexpired account-bound link.</summary>
    /// <param name="request">Validated input or owned session identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [EnableRateLimiting(PasswordPolicy.RateLimitPolicy)]
    [HttpPost(ApiRoutes.EmailVerify)]
    [ProducesResponseType(typeof(ApiResponse<VerificationResult>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> VerifyEmail([FromBody] VerifyEmailRequest request, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.VerifyEmailAsync(request, cancellationToken);

            return CreateSuccessResponse(new VerificationResult { Verified = true });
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

    /// <summary>Lists owned active sessions without tokens or hashes.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.AccountSessions)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<AccountSession>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> Sessions(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(await accounts.GetSessionsAsync(Actor(), CurrentSession(), cancellationToken));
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

    /// <summary>Ends one other owned session, including outstanding access tokens.</summary>
    /// <param name="sessionId">Validated input or owned session identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.AccountSession)]
    [ProducesResponseType(typeof(ApiResponse<SessionRevocationResult>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> RevokeSession([FromRoute] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.RevokeSessionsAsync(Actor(), CurrentSession(), sessionId, cancellationToken);

            return CreateSuccessResponse(new SessionRevocationResult { Revoked = true });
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

    /// <summary>Ends every session except the current one.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The security operation completed.</response>
    /// <response code="400">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="401">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="404">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="429">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="500">The input, session, configuration or service could not complete this operation.</response>
    /// <response code="503">The input, session, configuration or service could not complete this operation.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.AccountOtherSessions)]
    [ProducesResponseType(typeof(ApiResponse<SessionRevocationResult>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 429)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    [ProducesResponseType(typeof(ApiResponse<object>), 503)]
    public async Task<IActionResult> RevokeOthers(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;
            await accounts.RevokeSessionsAsync(Actor(), CurrentSession(), null, cancellationToken);

            return CreateSuccessResponse(new SessionRevocationResult { Revoked = true });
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

    private Guid CurrentSession()
    {
        return Guid.TryParse(User.FindFirstValue(TokenClaimNames.SessionId), out var id) ? id : throw new UnauthorizedAppException();
    }
}
