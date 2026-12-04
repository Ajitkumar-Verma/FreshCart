using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;

public interface IAccountSecurityRepository
{
    /// <summary>Marks an unchanged active account verified once and returns whether the write applied.</summary>
    Task<bool> ConfirmEmailAsync(Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion, CancellationToken cancellationToken = default);

    /// <summary>Lists active session families for the supplied account without exposing token material.</summary>
    Task<IReadOnlyList<AccountSession>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether the owned family has an unexpired, unrevoked refresh credential.</summary>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);

    /// <summary>Revokes either one other owned family or every family except the current one.</summary>
    Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default);
}
