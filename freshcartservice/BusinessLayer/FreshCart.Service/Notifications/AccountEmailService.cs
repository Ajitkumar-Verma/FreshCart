using Entities = FreshCart.Common.Entities;
using System.Globalization;
using FreshCart.Common.Auth;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Localization;
using FreshCart.IService.Auth;
using FreshCart.IService.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FreshCart.Service.Notifications;
public sealed class AccountEmailService(IEmailSender sender, IAccountSecurityService security, IOptions<SmtpOptions> smtp, IOptions<EmailVerificationOptions> verification, IOptions<PasswordRecoveryOptions> recovery, IErrorLocalizer localizer, ILogger<AccountEmailService> logger) : IAccountEmailService
{
    public async Task SendWelcomeAsync(Entities.Auth.UserAccount account, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
            return;
        await TrySendAsync(account, AccountEmailMessages.WelcomeTitle, AccountEmailMessages.WelcomeBody, verification.Value.Language, cancellationToken);
        if (account.EmailConfirmed || string.IsNullOrWhiteSpace(verification.Value.VerifyUrl))
            return;
        try
        {
            await security.SendVerificationAsync(account.Id, cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning("Automatic verification email failed after account creation ({ExceptionType}). The user can request another link.", exception.GetType().Name);
        }
    }

    public Task SendPasswordChangedAsync(Entities.Auth.UserAccount account, CancellationToken cancellationToken = default)
    {
        return TrySendAsync(account, AccountEmailMessages.PasswordChangedTitle, AccountEmailMessages.PasswordChangedBody, recovery.Value.Language, cancellationToken);
    }

    private bool IsConfigured()
    {
        return !string.IsNullOrWhiteSpace(smtp.Value.Host) && !string.IsNullOrWhiteSpace(smtp.Value.FromAddress);
    }

    private async Task TrySendAsync(Entities.Auth.UserAccount account, string titleKey, string bodyKey, string language, CancellationToken cancellationToken)
    {
        if (!IsConfigured())
            return;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
            var body = string.Format(CultureInfo.GetCultureInfo(language), localizer.GetMessage(bodyKey, language), account.DisplayName);
            await sender.SendAsync(account.Email, localizer.GetMessage(titleKey, language), body, timeout.Token);
        }
        catch (Exception exception)
        {
            // Account/password writes have committed; transport failures must not turn them into failed requests.
            logger.LogWarning("Account email {MessageKey} failed after a committed update ({ExceptionType}).", titleKey, exception.GetType().Name);
        }
    }
}
