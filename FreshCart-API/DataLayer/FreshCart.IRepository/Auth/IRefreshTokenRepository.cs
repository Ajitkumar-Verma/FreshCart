using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;

namespace FreshCart.IRepository.Auth;
public interface IRefreshTokenRepository
{
    /// <summary>Revokes every outstanding refresh token for an account after its password changes.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task RevokeAllAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Finds an unexpired, unrevoked refresh token by its hash.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="tokenHash">Token Hash.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Auth.RefreshTokenRecord?> GetActiveByHashAsync(IUnitOfWork unitOfWork, string tokenHash);

    /// <summary>Persists one hashed refresh token in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="token">Token.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Entities.Auth.RefreshTokenRecord token, Guid actorUserId);

    /// <summary>Revokes a refresh token only if it has not already been revoked.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="tokenId">Token Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> RevokeAsync(IUnitOfWork unitOfWork, Guid tokenId, Guid actorUserId);
}
