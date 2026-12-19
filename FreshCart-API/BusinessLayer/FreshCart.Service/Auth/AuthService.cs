using FreshCart.Service.Common;
using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Auth;
using FreshCart.Common.Constants;
using FreshCart.Common.Configuration;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using FreshCart.Common.Validation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace FreshCart.Service.Auth;
public sealed class AuthService(
    ICoreServices coreServices,
    IUserRepository users,
    IPasswordHasher<Entities.Auth.UserAccount> passwordHasher,
    IJwtTokenService tokenService,
    IRefreshTokenRepository refreshTokens,
    IOptions<BootstrapOptions> bootstrapOptions,
    IOptions<JwtOptions> jwtOptions,
    IAccountEmailService accountEmails
)
    : ServiceBase(coreServices), IAuthService
{
    public async Task<DTOs.Auth.Authentication> RegisterAsync(DTOs.Auth.RegisterInput request)
    {
        return await CreateAccountAsync(request.Email, request.DisplayName, request.PhoneNumber, request.Password, AppRoles.Customer, false);
    }

    public async Task<DTOs.Auth.Authentication> LoginAsync(DTOs.Auth.LoginInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var user = await users.GetByNormalizedEmailAsync(unitOfWork, NormalizeEmail(request.Email));
            Guard.ThrowIf<UnauthorizedAppException>(user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed, AppErrorCodes.InvalidCredentials);

            var roles = await users.GetRolesAsync(unitOfWork, user!.Id);

            var response = await IssueTokenPairAsync(unitOfWork, user, roles);

            await unitOfWork.Save();

            return response;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.Authentication> RefreshAsync(DTOs.Auth.RefreshTokenInput request)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.RefreshToken), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        var tokenHash = tokenService.HashRefreshToken(request.RefreshToken.Trim());

        try
        {
            var current = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.RefreshTokenRecord>(await refreshTokens.GetActiveByHashAsync(unitOfWork, tokenHash), AppErrorCodes.InvalidCredentials);

            var user = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, current.UserId), AppErrorCodes.InvalidCredentials);

            var roles = await users.GetRolesAsync(unitOfWork, user.Id);
            Guard.ThrowIfNot<UnauthorizedAppException>(await refreshTokens.RevokeAsync(unitOfWork, current.Id, user.Id), AppErrorCodes.InvalidCredentials);

            var response = await IssueTokenPairAsync(unitOfWork, user, roles, current.TokenFamilyId);

            await unitOfWork.Save();

            return response;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Auth.Authentication> CreatePlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request)
    {
        return await CreateAccountAsync(request.Email, request.DisplayName, null, request.Password, AppRoles.PlatformAdmin, false);
    }

    public async Task<DTOs.Auth.Authentication> BootstrapPlatformAdminAsync(DTOs.Auth.CreateSuperUserInput request, string? suppliedKey)
    {
        var expectedKey = bootstrapOptions.Value.SuperUserKey;
        var isKeyValid = !string.IsNullOrWhiteSpace(expectedKey) && !string.IsNullOrWhiteSpace(suppliedKey) && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expectedKey), Encoding.UTF8.GetBytes(suppliedKey));
        Guard.ThrowIfNot<ForbiddenAppException>(isKeyValid, AppErrorCodes.BootstrapKeyInvalid);

        return await CreateAccountAsync(request.Email, request.DisplayName, null, request.Password, AppRoles.PlatformAdmin, true);
    }

    /// <summary>Creates an account in a serializable unit of work, assigns its role, issues the first token pair and sends the welcome email after the commit.</summary>
    /// <param name="email">The account email.</param>
    /// <param name="displayName">The account display name.</param>
    /// <param name="phoneNumber">The optional phone number.</param>
    /// <param name="password">The plain password to hash.</param>
    /// <param name="roleName">The application role to assign.</param>
    /// <param name="requireFirstRoleAssignment">Whether the role must not have any active user yet.</param>
    /// <returns>The authentication result for the new account.</returns>
    private async Task<DTOs.Auth.Authentication> CreateAccountAsync(string email, string displayName, string? phoneNumber, string password, string roleName, bool requireFirstRoleAssignment)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        var user = MakeUser(unitOfWork, email, displayName, phoneNumber, password);

        DTOs.Auth.Authentication response;
        try
        {
            Guard.ThrowIf<ConflictAppException>(await users.GetByNormalizedEmailAsync(unitOfWork, user.NormalizedEmail) is not null, AppErrorCodes.AccountExists);

            var normalizedRoleName = roleName.ToUpperInvariant();
            var roleId = await users.GetRoleIdByNormalizedNameAsync(unitOfWork, normalizedRoleName);
            Guard.ThrowIf<ConfigurationAppException>(roleId is null, AppErrorCodes.RoleNotConfigured);

            Guard.ThrowIf<ConflictAppException>(requireFirstRoleAssignment && await users.HasActiveUserInRoleAsync(unitOfWork, roleId!.Value), AppErrorCodes.BootstrapAlreadyUsed);

            await users.CreateAsync(unitOfWork, user);

            user = await users.GetByIdAsync(unitOfWork, user.Id) ?? throw new InvalidOperationException("The created account could not be loaded.");

            await EnsureRoleAssignedAsync(unitOfWork, user.Id, roleId!.Value, user.Id);

            var roles = await users.GetRolesAsync(unitOfWork, user.Id);

            response = await IssueTokenPairAsync(unitOfWork, user, roles);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }

        await accountEmails.SendWelcomeAsync(Mapper.Map<DTOs.Auth.AccountEmailRecipient>(user));

        return response;
    }

    /// <summary>Validates the registration data and builds a new account with a hashed password.</summary>
    /// <param name="unitOfWork">The unit of work that generates the primary key.</param>
    /// <param name="email">The account email.</param>
    /// <param name="displayName">The account display name.</param>
    /// <param name="phoneNumber">The optional phone number.</param>
    /// <param name="password">The plain password to hash.</param>
    /// <returns>The new account entity.</returns>
    private Entities.Auth.UserAccount MakeUser(IUnitOfWork unitOfWork, string email, string displayName, string? phoneNumber, string password)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(email), AppErrorCodes.EmailRequired);
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(displayName), AppErrorCodes.DisplayNameRequired);
        Guard.ThrowIf<ValidationAppException>(password.Length < AuthPolicy.MinimumPasswordLength, AppErrorCodes.PasswordTooShort);

        email = email.Trim();
        displayName = displayName.Trim();

        var normalized = NormalizeEmail(email);
        var account = new Entities.Auth.UserAccount
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            Email = email,
            NormalizedEmail = normalized,
            UserName = email,
            NormalizedUserName = normalized,
            DisplayName = displayName,
            PhoneNumber = Guard.OptionalTrimmed(phoneNumber)
        };
        account.PasswordHash = passwordHasher.HashPassword(account, password);

        return account;
    }

    /// <summary>Normalizes an email address for lookups.</summary>
    /// <param name="email">The email address.</param>
    /// <returns>The trimmed upper-case email.</returns>
    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }

    /// <summary>Creates an access token and stores a new refresh token in the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="user">The authenticated user.</param>
    /// <param name="roles">The user's roles.</param>
    /// <param name="tokenFamilyId">The refresh token family to continue, or a new family when omitted.</param>
    /// <returns>The authentication result.</returns>
    private async Task<DTOs.Auth.Authentication> IssueTokenPairAsync(IUnitOfWork unitOfWork, Entities.Auth.UserAccount user, IReadOnlyList<string> roles, Guid? tokenFamilyId = null)
    {
        var familyId = tokenFamilyId ?? unitOfWork.GeneratePrimaryKey();
        var response = tokenService.CreateToken(Mapper.Map<DTOs.Auth.TokenSubject>(user), roles, familyId);
        var refreshToken = tokenService.CreateRefreshToken();
        var now = Clock.GetUtcNow().UtcDateTime;
        var refreshExpires = now.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);
        response.RefreshToken = refreshToken;
        response.RefreshTokenExpiresAtUtc = refreshExpires;

        await refreshTokens.CreateAsync(unitOfWork, new Entities.Auth.RefreshTokenRecord
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            UserId = user.Id,
            TokenHash = tokenService.HashRefreshToken(refreshToken),
            TokenFamilyId = familyId,
            ExpiresAt = refreshExpires
        }, user.Id);

        return response;
    }

    /// <summary>Assigns the role to the user, restoring a deleted assignment when one exists.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="userId">The user receiving the role.</param>
    /// <param name="roleId">The role to assign.</param>
    /// <param name="actorUserId">The actor recorded on the change.</param>
    private async Task EnsureRoleAssignedAsync(IUnitOfWork unitOfWork, Guid userId, Guid roleId, Guid? actorUserId = null)
    {
        var assignment = await users.GetRoleAssignmentAsync(unitOfWork, userId, roleId);
        if (assignment is null)
        {
            var id = unitOfWork.GeneratePrimaryKey();
            Guard.ThrowIfNot<ConflictAppException>(await users.CreateRoleAssignmentAsync(unitOfWork, id, userId, roleId, actorUserId), AppErrorCodes.Conflict);
        }
        else if (assignment.IsDeleted)
        {
            Guard.ThrowIfNot<ConflictAppException>(await users.RestoreRoleAssignmentAsync(unitOfWork, assignment.Id, actorUserId), AppErrorCodes.Conflict);
        }
    }
}
