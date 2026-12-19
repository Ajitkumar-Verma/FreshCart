using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;
public interface IAccountSecurityRepository
{
    /// <summary>Marks an unchanged active account verified once and returns whether the write applied.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="normalizedEmail">Normalized Email.</param>
    /// <param name="securityStamp">Security Stamp.</param>
    /// <param name="emailVersion">Email Version.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmEmailAsync(IUnitOfWork unitOfWork, Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion);

    /// <summary>Lists active session families for the supplied account without exposing token material.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Auth.AccountSession>> GetSessionsAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Checks whether the owned family has an unexpired, unrevoked refresh credential.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSessionActiveAsync(IUnitOfWork unitOfWork, Guid userId, Guid sessionId);

    /// <summary>Revokes either one other owned family or every family except the current one.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="currentSessionId">Current Session Id.</param>
    /// <param name="sessionId">Session Id.</param>
    /// <returns>The operation result.</returns>
    Task RevokeSessionsAsync(IUnitOfWork unitOfWork, Guid userId, Guid currentSessionId, Guid? sessionId);
}
