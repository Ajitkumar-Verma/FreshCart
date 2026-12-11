using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;

namespace FreshCart.Repository.Auth;
public sealed class AccountSecurityRepository(IUnitOfWork unitOfWork) : IAccountSecurityRepository
{
    public async Task<bool> ConfirmEmailAsync(Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.AccountSecurityConfirmEmail,
            new
            {
                UserId = userId,
                NormalizedEmail = normalizedEmail,
                SecurityStamp = securityStamp,
                EmailVersion = emailVersion
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Auth.AccountSession>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AccountSecuritySessions,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Auth.AccountSession>(command)).AsList();
    }

    public async Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AccountSecuritySessionActive,
            parameters: new
            {
                UserId = userId,
                SessionId = sessionId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.AccountSecurityRevokeSessions,
            parameters: new
            {
                UserId = userId,
                CurrentSessionId = currentSessionId,
                SessionId = sessionId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }
}
