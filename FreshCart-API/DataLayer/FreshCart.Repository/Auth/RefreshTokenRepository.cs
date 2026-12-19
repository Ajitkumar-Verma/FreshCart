using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using System.Data;

namespace FreshCart.Repository.Auth;
public sealed class RefreshTokenRepository : IRefreshTokenRepository
{
    public async Task RevokeAllAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthRefreshTokenRevokeAll,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Auth.RefreshTokenRecord?> GetActiveByHashAsync(IUnitOfWork unitOfWork, string tokenHash)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.RefreshTokenRecord>(
            StoredProcedures.AuthRefreshTokenGetActive,
            new
            {
                TokenHash = tokenHash
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Auth.RefreshTokenRecord token, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthRefreshTokenCreate,
            new
            {
                token.Id,
                token.UserId,
                token.TokenHash,
                token.TokenFamilyId,
                token.ExpiresAt,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> RevokeAsync(IUnitOfWork unitOfWork, Guid tokenId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.AuthRefreshTokenRevoke,
            new
            {
                TokenId = tokenId,
                UpdatedBy = actorUserId
            });
    }
}
