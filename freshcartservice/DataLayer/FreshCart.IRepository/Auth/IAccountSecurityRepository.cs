using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;
public interface IAccountSecurityRepository
{
    /// <summary>Marks an unchanged active account verified once and returns whether the write applied.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="normalizedEmail">Normalized Email.</param>
    /// <param name="securityStamp">Security Stamp.</param>
    /// <param name="emailVersion">Email Version.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmEmailAsync(Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion, CancellationToken cancellationToken = default);

    /// <summary>Lists active session families for the supplied account without exposing token material.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auth.AccountSession>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether the owned family has an unexpired, unrevoked refresh credential.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default);

    /// <summary>Revokes either one other owned family or every family except the current one.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default);
}
