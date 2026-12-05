using FreshCart.Common.Auth;

namespace FreshCart.IService.Notifications;

public interface IAccountEmailService
{
    /// <summary>Attempts welcome and configured verification emails after account creation; delivery failures do not undo the account.</summary>
    Task SendWelcomeAsync(UserAccount account, CancellationToken cancellationToken = default);

    /// <summary>Attempts a security confirmation after a committed password reset or change without exposing credentials or undoing the update.</summary>
    Task SendPasswordChangedAsync(UserAccount account, CancellationToken cancellationToken = default);
}
