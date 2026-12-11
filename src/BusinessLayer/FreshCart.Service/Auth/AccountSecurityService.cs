using Microsoft.Extensions.Configuration;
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
using FreshCart.IRepository.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Auth;
public sealed class AccountSecurityService(
    IUserRepository users,
    IAccountSecurityRepository security,
    IUnitOfWork unitOfWork,
    IDataProtectionProvider protection,
    IEmailSender emailSender,
    IOptions<EmailVerificationOptions> options,
    IOptions<SmtpOptions> smtp,
    IErrorLocalizer localizer,
    ILogger<AccountSecurityService> logger,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IAccountSecurityService
{
    private readonly ITimeLimitedDataProtector protector = protection.CreateProtector(AccountSecurityPolicy.TokenPurpose).ToTimeLimitedDataProtector();
    public async Task<Entities.Auth.EmailVerificationStatus> GetVerificationAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new UnauthorizedAppException();

        return new Entities.Auth.EmailVerificationStatus
        {
            Email = user.Email,
            Verified = user.EmailConfirmed,
            CanSend = !string.IsNullOrWhiteSpace(options.Value.VerifyUrl) && !string.IsNullOrWhiteSpace(smtp.Value.Host) && !string.IsNullOrWhiteSpace(smtp.Value.FromAddress)
        };
    }

    public async Task SendVerificationAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var status = await GetVerificationAsync(userId, cancellationToken);
        if (status.Verified)
            return;
        if (!status.CanSend)
            throw new ConfigurationAppException(AccountSecurityPolicy.NotConfigured);
        var user = await users.GetByIdAsync(userId, cancellationToken) ?? throw new UnauthorizedAppException();
        var token = protector.Protect(JsonSerializer.Serialize(new AccountSecurityServiceVerificationTicket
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
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
            await emailSender.SendAsync(user.Email, localizer.GetMessage(AccountSecurityPolicy.EmailTitle, language), body, timeout.Token);
        }
        catch (OperationCanceledException)when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogWarning("Verification email delivery failed ({ExceptionType}).", exception.GetType().Name);
            throw new ServiceUnavailableAppException();
        }
    }

    public async Task VerifyEmailAsync(DTOs.Auth.VerifyEmailInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        AccountSecurityServiceVerificationTicket ticket;
        try
        {
            ticket = JsonSerializer.Deserialize<AccountSecurityServiceVerificationTicket>(protector.Unprotect(request.Token)) ?? throw new CryptographicException();
        }
        catch (Exception exception)when (exception is CryptographicException or JsonException or FormatException or ArgumentException)
        {
            throw new ValidationAppException(AccountSecurityPolicy.InvalidToken);
        }

        if (ticket.UserId == Guid.Empty || ticket.NormalizedEmail != request.Email.Trim().ToUpperInvariant())
            throw new ValidationAppException(AccountSecurityPolicy.InvalidToken);
        // The conditional single-table write is the concurrency guard: only one link can confirm this version.
        if (!await security.ConfirmEmailAsync(ticket.UserId, ticket.NormalizedEmail, ticket.SecurityStamp, ticket.EmailVersion, cancellationToken))
            throw new ValidationAppException(AccountSecurityPolicy.InvalidToken);
    }

    public Task<bool> IsSessionActiveAsync(Guid userId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        return security.IsSessionActiveAsync(userId, sessionId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Auth.AccountSession>> GetSessionsAsync(Guid userId, Guid currentSessionId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var sessions = await security.GetSessionsAsync(userId, cancellationToken);
        foreach (var session in sessions)
            session.IsCurrent = session.Id == currentSessionId;

        return sessions;
    }

    public async Task RevokeSessionsAsync(Guid userId, Guid currentSessionId, Guid? sessionId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (sessionId == currentSessionId || sessionId == Guid.Empty)
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (!await security.IsSessionActiveAsync(userId, currentSessionId, cancellationToken))
                throw new UnauthorizedAppException();
            if (sessionId.HasValue && !await security.IsSessionActiveAsync(userId, sessionId.Value, cancellationToken))
                throw new NotFoundAppException();
            await security.RevokeSessionsAsync(userId, currentSessionId, sessionId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }
}
