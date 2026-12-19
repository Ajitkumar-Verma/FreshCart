using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;

namespace FreshCart.Repository.Auth;
public sealed class AccountSecurityRepository : IAccountSecurityRepository
{
    public async Task<bool> ConfirmEmailAsync(IUnitOfWork unitOfWork, Guid userId, string normalizedEmail, string? securityStamp, Guid emailVersion)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.AccountSecurityConfirmEmail,
            new
            {
                UserId = userId,
                NormalizedEmail = normalizedEmail,
                SecurityStamp = securityStamp,
                EmailVersion = emailVersion
            });
    }

    public async Task<IReadOnlyList<Entities.Auth.AccountSession>> GetSessionsAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Auth.AccountSession>(
            StoredProcedures.AccountSecuritySessions,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<bool> IsSessionActiveAsync(IUnitOfWork unitOfWork, Guid userId, Guid sessionId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.AccountSecuritySessionActive,
            new
            {
                UserId = userId,
                SessionId = sessionId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task RevokeSessionsAsync(IUnitOfWork unitOfWork, Guid userId, Guid currentSessionId, Guid? sessionId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AccountSecurityRevokeSessions,
            new
            {
                UserId = userId,
                CurrentSessionId = currentSessionId,
                SessionId = sessionId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
