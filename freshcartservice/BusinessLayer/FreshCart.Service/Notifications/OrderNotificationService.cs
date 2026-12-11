using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Notifications;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using FreshCart.Common.Localization;
using System.Globalization;
using System.Data;

namespace FreshCart.Service.Notifications;
public sealed class OrderNotificationService(
    IOrderEmailRepository emails,
    IOrderDocumentRepository documents,
    IUnitOfWork unitOfWork,
    IEmailSender sender,
    IOptions<SmtpOptions> options,
    IOptions<OrderNotificationOptions> notificationOptions,
    IErrorLocalizer localizer,
    ILogger<OrderNotificationService> logger,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IOrderNotificationService
{
    public async Task QueueAsync(Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, CancellationToken cancellationToken = default, string? customerNote = null)
    {
        var purchaser = await documents.GetRecipientAsync(orderId, cancellationToken) ?? throw new NotFoundAppException();
        var settings = notificationOptions.Value;
        var culture = CultureInfo.GetCultureInfo(settings.Language);
        var localizedArguments = arguments.Select(argument => argument switch
        {
            OrderNotificationStatus status => localizer.GetMessage(status.ResourceKey, settings.Language),
            _ => argument
        }).ToArray();
        var title = string.Format(culture, localizer.GetMessage(titleCode, settings.Language), localizedArguments);
        var message = string.Format(culture, localizer.GetMessage(messageCode, settings.Language), localizedArguments);
        if (!string.IsNullOrWhiteSpace(customerNote))
            message += Environment.NewLine + Environment.NewLine + customerNote.Trim();
        if (!string.IsNullOrWhiteSpace(settings.FrontendUrl))
        {
            var orderLink = new Uri(new Uri(settings.FrontendUrl), OrderEmailPolicy.OrdersPageFragment).AbsoluteUri;
            message += Environment.NewLine + string.Format(culture, localizer.GetMessage(OrderNotificationMessages.OrderLink, settings.Language), orderLink);
        }

        var email = new Entities.Notifications.OrderEmail
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            OrderId = orderId,
            UserId = purchaser.UserId,
            Recipient = purchaser.Email,
            Title = title,
            Message = message
        };
        await emails.CreateInboxAsync(email, actorUserId, cancellationToken);

        await emails.CreateAsync(email, actorUserId, cancellationToken);
    }

    public async Task<bool> DispatchNextAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(options.Value.Host) || string.IsNullOrWhiteSpace(options.Value.FromAddress))
            return false;
        var leaseToken = UnitOfWork.GeneratePrimaryKey();
        var email = await ClaimNextAsync(leaseToken, cancellationToken);
        if (email is null)
            return false;
        byte status;
        try
        {
            using var sendTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            sendTimeout.CancelAfter(TimeSpan.FromSeconds(OrderEmailPolicy.SendTimeoutSeconds));
            await sender.SendAsync(email.Recipient, email.Title, email.Message, sendTimeout.Token);
            status = OrderEmailPolicy.Sent;
        }
        catch (OperationCanceledException)when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            status = email.Attempts >= OrderEmailPolicy.MaximumAttempts ? OrderEmailPolicy.Failed : OrderEmailPolicy.Pending;
            logger.LogWarning(exception, "Email {EmailId} failed on attempt {Attempt}.", email.Id, email.Attempts);
        }

        var nextAttempt = DateTime.UtcNow.AddSeconds(Math.Min(OrderEmailPolicy.MaximumRetryDelaySeconds, OrderEmailPolicy.InitialRetryDelaySeconds * Math.Pow(2, Math.Min(email.Attempts, OrderEmailPolicy.MaximumRetryExponent))));
        await emails.CompleteAsync(email.Id, leaseToken, status, nextAttempt, cancellationToken);

        return true;
    }

    public async Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await emails.GetRecentAsync(OrderEmailPolicy.MaximumListSize, cancellationToken);
    }

    public async Task RetryFailedAsync(Guid emailId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (emailId == Guid.Empty || actorUserId == Guid.Empty)
            throw new ValidationAppException();
        if (!await emails.RetryFailedAsync(emailId, actorUserId, cancellationToken))
            throw new ConflictAppException();
    }

    private async Task<Entities.Notifications.OrderEmail?> ClaimNextAsync(Guid leaseToken, CancellationToken cancellationToken)
    {
        // Pooled SQL connections can retain the isolation level used by checkout.
        // READPAST requires an explicit read-committed claim transaction.
        await UnitOfWork.BeginAsync(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            var email = await ClaimOrderEmailAndReadAsync(leaseToken, OrderEmailPolicy.LeaseSeconds, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return email;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private async Task<Entities.Notifications.OrderEmail?> ClaimOrderEmailAndReadAsync(Guid leaseToken, int leaseSeconds, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await emails.ClaimAsync(leaseToken, leaseSeconds, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Notifications.OrderEmail? result = Guard.Found(await emails.GetClaimedAsync(leaseToken, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
