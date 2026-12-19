using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Auth;
using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using System.Data;

namespace FreshCart.Repository.Auth;
public sealed class UserRepository : IUserRepository
{
    public async Task<Entities.Auth.ProfilePicture?> GetProfilePictureAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.ProfilePicture>(
            StoredProcedures.AuthUserPictureGet,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SetProfilePictureAsync(IUnitOfWork unitOfWork, Guid userId, byte[]? content, string? contentType)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.AuthUserPictureSet,
            new
            {
                UserId = userId,
                Content = content,
                ContentType = contentType
            });
    }

    public async Task UpdatePasswordAsync(IUnitOfWork unitOfWork, Guid userId, string passwordHash, string securityStamp)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthUserPasswordUpdate,
            new
            {
                UserId = userId,
                PasswordHash = passwordHash,
                SecurityStamp = securityStamp
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Auth.UserAccount?> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.UserAccount>(
            StoredProcedures.AuthUserGetAccountById,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Auth.UserAccount?> GetByNormalizedEmailAsync(IUnitOfWork unitOfWork, string normalizedEmail)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.UserAccount>(
            StoredProcedures.AuthUserGetByEmail,
            new
            {
                NormalizedEmail = normalizedEmail
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<string>> GetRolesAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<string>(
            StoredProcedures.AuthUserGetRoles,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Guid?> GetRoleIdByNormalizedNameAsync(IUnitOfWork unitOfWork, string normalizedRoleName)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Guid?>(
            StoredProcedures.AuthRoleGetByNormalizedName,
            new
            {
                NormalizedName = normalizedRoleName
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> HasActiveUserInRoleAsync(IUnitOfWork unitOfWork, Guid roleId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.AuthUserHasActiveRole,
            new
            {
                RoleId = roleId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Auth.UserAccount user)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthUserCreate,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateRoleAssignmentAsync(IUnitOfWork unitOfWork, Guid id, Guid userId, Guid roleId, Guid? actorUserId = null)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.AuthUserRoleCreate,
            new
            {
                Id = id,
                UserId = userId,
                RoleId = roleId,
                ActorUserId = actorUserId
            });
    }

    public async Task<Entities.Auth.UserRoleState?> GetRoleAssignmentAsync(IUnitOfWork unitOfWork, Guid userId, Guid roleId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.UserRoleState>(
            StoredProcedures.AuthUserRoleGet,
            new
            {
                UserId = userId,
                RoleId = roleId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> RestoreRoleAssignmentAsync(IUnitOfWork unitOfWork, Guid id, Guid? actorUserId = null)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.AuthUserRoleRestore,
            new
            {
                Id = id,
                ActorUserId = actorUserId
            });
    }

    public async Task<IReadOnlyList<Entities.Auth.ManagedUserRecord>> GetAllManagedUsersAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Auth.ManagedUserRecord>(
            StoredProcedures.AuthUserGetAll,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Auth.ManagedUserPageRecord>> GetManagedUserPageAsync(IUnitOfWork unitOfWork, PageArguments page, string? roleName)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Auth.ManagedUserPageRecord>(unitOfWork, StoredProcedures.AuthUserGetPage, page, new { RoleName = roleName });
    }

    public async Task<Entities.Auth.ManagedUserRecord?> GetManagedUserByIdAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Auth.ManagedUserRecord>(
            StoredProcedures.AuthUserGetById,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Auth.UserRoleAssignment>> GetManagedUserRoleAssignmentsAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Auth.UserRoleAssignment>(
            StoredProcedures.AuthUserGetRoleAssignments,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<int> GetActiveUserCountInRoleAsync(IUnitOfWork unitOfWork, Guid roleId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<int>(
            StoredProcedures.AuthUserGetActiveRoleUserCount,
            new
            {
                RoleId = roleId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateManagedUserAsync(IUnitOfWork unitOfWork, Guid userId, string email, string normalizedEmail, string displayName, string? phoneNumber, Guid updatedBy)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthUserUpdate,
            new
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
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task SoftDeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid deletedBy)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.AuthUserSoftDelete,
            new
            {
                UserId = userId,
                DeletedBy = deletedBy
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
