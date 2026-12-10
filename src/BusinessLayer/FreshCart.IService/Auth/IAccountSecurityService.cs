using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
public interface IAccountSecurityService
{
    /// <summary>Reads the current email verification state and configuration availability for an active account.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<EmailVerificationStatus> GetVerificationAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Sends an expiring verification link bound to the current account, email and credential version.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SendVerificationAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Verifies an unchanged account using its unexpired link once; rejects reused or mismatched links.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);

    /// <summary>Lists owned active session families and identifies the current family without exposing credentials.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<AccountSession>> GetSessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken = default);

    /// <summary>Revokes one other owned session, or all other sessions, including their outstanding access tokens.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default);

    /// <summary>Checks that a signed access token belongs to an active persisted session family.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);
}
