using DTOs = FreshCart.Common.Dto;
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
    public async Task SendWelcomeAsync(DTOs.Auth.AccountEmailRecipient account)
    {
        if (!IsConfigured())
            return;
        await TrySendAsync(account, AccountEmailMessages.WelcomeTitle, AccountEmailMessages.WelcomeBody, verification.Value.Language);
        if (account.EmailConfirmed || string.IsNullOrWhiteSpace(verification.Value.VerifyUrl))
            return;
        try
        {
            await security.SendVerificationAsync(account.UserId);
        }
        catch (Exception exception)
        {
            logger.LogWarning("Automatic verification email failed after account creation ({ExceptionType}). The user can request another link.", exception.GetType().Name);
        }
    }

    public Task SendPasswordChangedAsync(DTOs.Auth.AccountEmailRecipient account)
    {
        return TrySendAsync(account, AccountEmailMessages.PasswordChangedTitle, AccountEmailMessages.PasswordChangedBody, recovery.Value.Language);
    }

    /// <summary>Tests whether SMTP delivery is configured.</summary>
    /// <returns>True when a host and sender address are set.</returns>
    private bool IsConfigured()
    {
        return !string.IsNullOrWhiteSpace(smtp.Value.Host) && !string.IsNullOrWhiteSpace(smtp.Value.FromAddress);
    }

    /// <summary>Sends an account email after the change has committed; a failure is logged and never raised.</summary>
    /// <param name="account">Account receiving the email.</param>
    /// <param name="titleKey">Localisation key of the subject.</param>
    /// <param name="bodyKey">Localisation key of the body.</param>
    /// <param name="language">Language of the message.</param>
    /// <returns>A task that completes when the attempt has finished.</returns>
    private async Task TrySendAsync(DTOs.Auth.AccountEmailRecipient account, string titleKey, string bodyKey, string language)
    {
        if (!IsConfigured())
            return;
        try
        {
            var body = string.Format(CultureInfo.GetCultureInfo(language), localizer.GetMessage(bodyKey, language), account.DisplayName);
            await sender.SendAsync(account.Email, localizer.GetMessage(titleKey, language), body).WaitAsync(TimeSpan.FromSeconds(PasswordPolicy.EmailTimeoutSeconds));
        }
        catch (Exception exception)
        {
            // Account/password writes have committed; transport failures must not turn them into failed requests.
            logger.LogWarning("Account email {MessageKey} failed after a committed update ({ExceptionType}).", titleKey, exception.GetType().Name);
        }
    }
}
