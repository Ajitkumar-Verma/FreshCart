using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Auth;

namespace FreshCart.IService.Notifications;
/// <summary>Sends account lifecycle emails after the account change has committed.</summary>
public interface IAccountEmailService
{
    /// <summary>Attempts welcome and configured verification emails after account creation; delivery failures do not undo the account.</summary>
    /// <param name="account">The recipient.</param>
    /// <returns>The operation result.</returns>
    Task SendWelcomeAsync(DTOs.Auth.AccountEmailRecipient account);

    /// <summary>Attempts a security confirmation after a committed password reset or change without exposing credentials or undoing the update.</summary>
    /// <param name="account">The recipient.</param>
    /// <returns>The operation result.</returns>
    Task SendPasswordChangedAsync(DTOs.Auth.AccountEmailRecipient account);
}
