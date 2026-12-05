using Dapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using System.Data;

namespace FreshCart.Repository.Auth;

public sealed class UserRepository(IUnitOfWork unitOfWork) : IUserRepository
{
    public Task<ProfilePicture?> GetProfilePictureAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserPictureGet,
                    parameters: new
                    {
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ProfilePicture>(command);
            }, cancellationToken);
    }

    public Task<bool> SetProfilePictureAsync(Guid userId, byte[]? content, string? contentType, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserPictureSet,
                    parameters: new
                    {
                        UserId = userId,
                        Content = content,
                        ContentType = contentType
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task UpdatePasswordAsync(Guid userId, string passwordHash, string securityStamp, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserPasswordUpdate,
                    parameters: new
                    {
                        UserId = userId,
                        PasswordHash = passwordHash,
                        SecurityStamp = securityStamp
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public Task<UserAccount?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetAccountById,
                    parameters: new
                    {
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<UserAccount>(command);
            }, cancellationToken);
    }

    public async Task<UserAccount?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetByEmail,
                    parameters: new
                    {
                        NormalizedEmail = normalizedEmail
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<UserAccount>(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetRoles,
                    parameters: new
                    {
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<string>(command)).AsList();
            },
            cancellationToken: cancellationToken);
    }

    public async Task<Guid?> GetRoleIdByNormalizedNameAsync(string normalizedRoleName, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.RoleGetByNormalizedName,
                    parameters: new
                    {
                        NormalizedName = normalizedRoleName
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<Guid?>(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task<bool> HasActiveUserInRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserHasActiveRole,
                    parameters: new
                    {
                        RoleId = roleId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task CreateAsync(UserAccount user, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserCreate,
                    parameters: new
                    {
                        user.Id,
                        user.Email,
                        user.NormalizedEmail,
                        user.UserName,
                        user.NormalizedUserName,
                        user.DisplayName,
                        user.PhoneNumber,
                        user.PasswordHash
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task AssignRoleAsync(Guid userId, Guid roleId, Guid? actorUserId = null, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserRoleCreate,
                    parameters: new
                    {
                        UserId = userId,
                        RoleId = roleId,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<ManagedUserRecord>> GetAllManagedUsersAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetAll,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<ManagedUserRecord>(command)).AsList();
            },
            cancellationToken: cancellationToken);
    }

    public async Task<ManagedUserRecord?> GetManagedUserByIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetById,
                    parameters: new
                    {
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ManagedUserRecord>(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<UserRoleAssignment>> GetManagedUserRoleAssignmentsAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetRoleAssignments,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<UserRoleAssignment>(command)).AsList();
            },
            cancellationToken: cancellationToken);
    }

    public async Task<int> GetActiveUserCountInRoleAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserGetActiveRoleUserCount,
                    parameters: new
                    {
                        RoleId = roleId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<int>(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task UpdateManagedUserAsync(Guid userId, string email, string normalizedEmail, string displayName, string? phoneNumber, Guid updatedBy, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserUpdate,
                    parameters: new
                    {
                        UserId = userId,
                        Email = email,
                        NormalizedEmail = normalizedEmail,
                        UserName = email,
                        NormalizedUserName = normalizedEmail,
                        DisplayName = displayName,
                        PhoneNumber = phoneNumber,
                        UpdatedBy = updatedBy
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            },
            cancellationToken: cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid userId, Guid deletedBy, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Auth.UserSoftDelete,
                    parameters: new
                    {
                        UserId = userId,
                        DeletedBy = deletedBy
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            },
            cancellationToken: cancellationToken);
    }
}
