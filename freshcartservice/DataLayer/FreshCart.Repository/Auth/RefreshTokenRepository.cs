using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using System.Data;

namespace FreshCart.Repository.Auth;
public sealed class RefreshTokenRepository(IUnitOfWork unitOfWork) : IRefreshTokenRepository
{
    public async Task RevokeAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AuthRefreshTokenRevokeAll,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<Entities.Auth.RefreshTokenRecord?> GetActiveByHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AuthRefreshTokenGetActive,
            parameters: new
            {
                TokenHash = tokenHash
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Auth.RefreshTokenRecord>(command);
    }

    public async Task CreateAsync(Entities.Auth.RefreshTokenRecord token, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AuthRefreshTokenCreate,
            parameters: new
            {
                token.Id,
                token.UserId,
                token.TokenHash,
                token.TokenFamilyId,
                token.ExpiresAt,
                CreatedBy = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<bool> RevokeAsync(Guid tokenId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.AuthRefreshTokenRevoke,
            new
            {
                TokenId = tokenId,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }
}
