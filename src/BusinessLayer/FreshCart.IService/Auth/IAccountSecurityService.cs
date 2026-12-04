using FreshCart.Common.Auth;

namespace FreshCart.IService.Auth;

public interface IAccountSecurityService
{
    /// <summary>Reads the current email verification state and configuration availability for an active account.</summary>
    Task<EmailVerificationStatus> GetVerificationAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Sends an expiring verification link bound to the current account, email and credential version.</summary>
    Task SendVerificationAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Verifies an unchanged account using its unexpired link once; rejects reused or mismatched links.</summary>
    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);

    /// <summary>Lists owned active session families and identifies the current family without exposing credentials.</summary>
    Task<IReadOnlyList<AccountSession>> GetSessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken = default);

    /// <summary>Revokes one other owned session, or all other sessions, including their outstanding access tokens.</summary>
    Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default);

    /// <summary>Checks that a signed access token belongs to an active persisted session family.</summary>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);
}
