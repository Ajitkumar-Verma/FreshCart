using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using System.Data;

namespace FreshCart.Repository.Auth;
public sealed class UserRepository(IUnitOfWork unitOfWork) : IUserRepository
{
    public Task<Entities.Auth.ProfilePicture?> GetProfilePictureAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserPictureGet, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Auth.ProfilePicture>(command);
        }, cancellationToken);
    }

    public Task<bool> SetProfilePictureAsync(Guid userId, byte[]? content, string? contentType, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserPictureSet, parameters: new { UserId = userId, Content = content, ContentType = contentType }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task UpdatePasswordAsync(Guid userId, string passwordHash, string securityStamp, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserPasswordUpdate, parameters: new { UserId = userId, PasswordHash = passwordHash, SecurityStamp = securityStamp }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public Task<Entities.Auth.UserAccount?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetAccountById, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Auth.UserAccount>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Auth.UserAccount?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetByEmail, parameters: new { NormalizedEmail = normalizedEmail }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Auth.UserAccount>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetRoles, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<string>(command)).AsList();
        }, cancellationToken: cancellationToken);
    }

    public async Task<Guid?> GetRoleIdByNormalizedNameAsync(string normalizedRoleName, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthRoleGetByNormalizedName, parameters: new { NormalizedName = normalizedRoleName }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Guid?>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task<bool> HasActiveUserInRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserHasActiveRole, parameters: new { RoleId = roleId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task CreateAsync(Entities.Auth.UserAccount user, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserCreate, parameters: new { user.Id, user.Email, user.NormalizedEmail, user.UserName, user.NormalizedUserName, user.DisplayName, user.PhoneNumber, user.PasswordHash }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId, Guid? actorUserId = null, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserRoleCreate, parameters: new { UserId = userId, RoleId = roleId, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Auth.ManagedUserRecord>> GetAllManagedUsersAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetAll, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Auth.ManagedUserRecord>(command)).AsList();
        }, cancellationToken: cancellationToken);
    }

    public async Task<Entities.Auth.ManagedUserRecord?> GetManagedUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetById, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Auth.ManagedUserRecord>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Auth.UserRoleAssignment>> GetManagedUserRoleAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetRoleAssignments, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Auth.UserRoleAssignment>(command)).AsList();
        }, cancellationToken: cancellationToken);
    }

    public async Task<int> GetActiveUserCountInRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserGetActiveRoleUserCount, parameters: new { RoleId = roleId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<int>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task UpdateManagedUserAsync(Guid userId, string email, string normalizedEmail, string displayName, string? phoneNumber, Guid updatedBy, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserUpdate, parameters: new { UserId = userId, Email = email, NormalizedEmail = normalizedEmail, UserName = email, NormalizedUserName = normalizedEmail, DisplayName = displayName, PhoneNumber = phoneNumber, UpdatedBy = updatedBy }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid userId, Guid deletedBy, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.AuthUserSoftDelete, parameters: new { UserId = userId, DeletedBy = deletedBy }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken: cancellationToken);
    }
}
