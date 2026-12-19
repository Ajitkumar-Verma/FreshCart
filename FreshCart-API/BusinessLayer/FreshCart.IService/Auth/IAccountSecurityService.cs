using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;
/// <summary>Email verification and session management for an account.</summary>
public interface IAccountSecurityService
{
    /// <summary>Reads the current email verification state and configuration availability for an active account.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Auth.EmailVerificationStatus> GetVerificationAsync(Guid userId);

    /// <summary>Sends an expiring verification link bound to the current account, email and credential version.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task SendVerificationAsync(Guid userId);

    /// <summary>Verifies an unchanged account using its unexpired link once; rejects reused or mismatched links.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task VerifyEmailAsync(DTOs.Auth.VerifyEmailInput request);

    /// <summary>Lists owned active session families and identifies the current family without exposing credentials.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Auth.AccountSession>> GetSessionsAsync(Guid userId, Guid currentSessionId);

    /// <summary>Revokes one other owned session, or all other sessions, including their outstanding access tokens.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <returns>The operation result.</returns>
    Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId);

    /// <summary>Checks that a signed access token belongs to an active persisted session family.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId);
}
