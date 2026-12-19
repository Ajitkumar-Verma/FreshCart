using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using FreshCart.Common.Auth;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Auth;
public sealed class AccountSecurityService(
    ICoreServices coreServices,
    IUserRepository users,
    IAccountSecurityRepository security,
    IDataProtectionProvider protection,
    IEmailSender emailSender,
    IOptions<EmailVerificationOptions> options,
    IOptions<SmtpOptions> smtp,
    IErrorLocalizer localizer,
    ILogger<AccountSecurityService> logger
)
    : ServiceBase(coreServices), IAccountSecurityService
{
    private readonly ITimeLimitedDataProtector _protector = protection.CreateProtector(AccountSecurityPolicy.TokenPurpose).ToTimeLimitedDataProtector();

    public async Task<DTOs.Auth.EmailVerificationStatus> GetVerificationAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Auth.EmailVerificationStatus, DTOs.Auth.EmailVerificationStatus>(await GetVerificationAsync(unitOfWork, userId));
    }

    public async Task SendVerificationAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var status = await GetVerificationAsync(unitOfWork, userId);
        if (status.Verified)
        {
            return;
        }

        Guard.ThrowIfNot<ConfigurationAppException>(status.CanSend, AccountSecurityPolicy.NotConfigured);

        var user = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, userId), AppErrorCodes.Unauthorized);

        var token = _protector.Protect(JsonSerializer.Serialize(new AccountSecurityServiceVerificationTicket
        {
            UserId = user.Id,
            NormalizedEmail = user.NormalizedEmail,
            SecurityStamp = user.SecurityStamp,
            EmailVersion = user.EmailVerificationVersion
        }), TimeSpan.FromMinutes(AccountSecurityPolicy.TokenLifetimeMinutes));
        var link = options.Value.VerifyUrl + "?verifyEmail=" + Uri.EscapeDataString(user.Email) + "&verificationToken=" + Uri.EscapeDataString(token);
        var language = options.Value.Language;
        var body = string.Format(CultureInfo.GetCultureInfo(language), localizer.GetMessage(AccountSecurityPolicy.EmailBody, language), link, AccountSecurityPolicy.TokenLifetimeMinutes);

        try
        {
            await emailSender.SendAsync(user.Email, localizer.GetMessage(AccountSecurityPolicy.EmailTitle, language), body).WaitAsync(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
        }
        catch (Exception exception)
        {
            logger.LogWarning("Verification email delivery failed ({ExceptionType}).", exception.GetType().Name);
            throw new ServiceUnavailableAppException();
        }
    }

    public async Task VerifyEmailAsync(DTOs.Auth.VerifyEmailInput request)
    {
        AccountSecurityServiceVerificationTicket ticket;
        try
        {
            ticket = JsonSerializer.Deserialize<AccountSecurityServiceVerificationTicket>(_protector.Unprotect(request.Token)) ?? throw new CryptographicException();
        }
        catch (Exception exception) when (exception is CryptographicException or JsonException or FormatException or ArgumentException)
        {
            throw new ValidationAppException(AccountSecurityPolicy.InvalidToken);
        }

        Guard.ThrowIf<ValidationAppException>(ticket.UserId == Guid.Empty || ticket.NormalizedEmail != request.Email.Trim().ToUpperInvariant(), AccountSecurityPolicy.InvalidToken);

        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            // The conditional single-table write is the concurrency guard: only one link can confirm this version.
            Guard.ThrowIfNot<ValidationAppException>(await security.ConfirmEmailAsync(unitOfWork, ticket.UserId, ticket.NormalizedEmail, ticket.SecurityStamp, ticket.EmailVersion), AccountSecurityPolicy.InvalidToken);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await security.IsSessionActiveAsync(unitOfWork, userId, sessionId);
    }

    public async Task<IReadOnlyList<DTOs.Auth.AccountSession>> GetSessionsAsync(Guid userId, Guid currentSessionId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var sessions = await security.GetSessionsAsync(unitOfWork, userId);
        foreach (var session in sessions)
        {
            session.IsCurrent = session.Id == currentSessionId;
        }

        return Mapper.Map<IReadOnlyList<Entities.Auth.AccountSession>, IReadOnlyList<DTOs.Auth.AccountSession>>(sessions);
    }

    public async Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId)
    {
        Guard.ThrowIf<ValidationAppException>(sessionId == currentSessionId || sessionId == Guid.Empty, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            Guard.ThrowIfNot<UnauthorizedAppException>(await security.IsSessionActiveAsync(unitOfWork, userId, currentSessionId), AppErrorCodes.Unauthorized);
            Guard.ThrowIf<NotFoundAppException>(sessionId.HasValue && !await security.IsSessionActiveAsync(unitOfWork, userId, sessionId.Value), AppErrorCodes.NotFound);

            await security.RevokeSessionsAsync(unitOfWork, userId, currentSessionId, sessionId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Loads the verification status of a user within the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="userId">The user whose status is read.</param>
    /// <returns>The email verification status.</returns>
    private async Task<Entities.Auth.EmailVerificationStatus> GetVerificationAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        var user = Guard.ThrowIfNull<UnauthorizedAppException, Entities.Auth.UserAccount>(await users.GetByIdAsync(unitOfWork, userId), AppErrorCodes.Unauthorized);

        return new Entities.Auth.EmailVerificationStatus
        {
            Email = user.Email,
            Verified = user.EmailConfirmed,
            CanSend = !string.IsNullOrWhiteSpace(options.Value.VerifyUrl) && !string.IsNullOrWhiteSpace(smtp.Value.Host) && !string.IsNullOrWhiteSpace(smtp.Value.FromAddress)
        };
    }
}
