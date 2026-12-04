using Dapper;
using System.Data;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
namespace FreshCart.Repository.Auth;
public sealed class AccountSecurityRepository(IUnitOfWork unitOfWork) : IAccountSecurityRepository
{
    public Task<bool> ConfirmEmailAsync(Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.AccountSecurity.ConfirmEmail,
                    parameters: new
                    {
                        UserId = userId,
                        NormalizedEmail = normalizedEmail,
                        SecurityStamp = securityStamp,
                        EmailVersion = emailVersion
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<AccountSession>> GetSessionsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.AccountSecurity.Sessions,
                    parameters: new
                    {
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<AccountSession>(command)).AsList();
            }, cancellationToken);
    }

    public Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.AccountSecurity.SessionActive,
                    parameters: new
                    {
                        UserId = userId,
                        SessionId = sessionId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.AccountSecurity.RevokeSessions,
                    parameters: new
                    {
                        UserId = userId,
                        CurrentSessionId = currentSessionId,
                        SessionId = sessionId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

}
