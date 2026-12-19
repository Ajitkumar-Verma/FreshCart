using FreshCart.Common.Contracts;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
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

namespace FreshCart.Service.Notifications;
public sealed class OrderNotificationService(
    ICoreServices coreServices,
    IOrderEmailRepository emails,
    IOrderDocumentRepository documents,
    IEmailSender sender,
    IOptions<SmtpOptions> options,
    IOptions<OrderNotificationOptions> notificationOptions,
    IErrorLocalizer localizer,
    ILogger<OrderNotificationService> logger
)
    : ServiceBase(coreServices), IOrderNotificationService
{
    public async Task QueueAsync(Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, string? customerNote = null)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            await QueueAsync(unitOfWork, orderId, titleCode, messageCode, arguments, actorUserId, customerNote);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task QueueAsync(IUnitOfWork unitOfWork, Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, string? customerNote = null)
    {
        var purchaser = Guard.Found(await documents.GetRecipientAsync(unitOfWork, orderId));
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
            Id = unitOfWork.GeneratePrimaryKey(),
            OrderId = orderId,
            UserId = purchaser.UserId,
            Recipient = purchaser.Email,
            Title = title,
            Message = message
        };
        await emails.CreateInboxAsync(unitOfWork, email, actorUserId);

        await emails.CreateAsync(unitOfWork, email, actorUserId);
    }

    public async Task<bool> DispatchNextAsync()
    {
        if (string.IsNullOrWhiteSpace(options.Value.Host) || string.IsNullOrWhiteSpace(options.Value.FromAddress))
            return false;

        var (email, leaseToken) = await ClaimNextAsync();
        if (email is null)
            return false;

        byte status;
        try
        {
            await sender.SendAsync(email.Recipient, email.Title, email.Message).WaitAsync(TimeSpan.FromSeconds(OrderEmailPolicy.SendTimeoutSeconds));
            status = OrderEmailPolicy.Sent;
        }
        catch (Exception exception)
        {
            status = email.Attempts >= OrderEmailPolicy.MaximumAttempts ? OrderEmailPolicy.Failed : OrderEmailPolicy.Pending;
            logger.LogWarning(exception, "Email {EmailId} failed on attempt {Attempt}.", email.Id, email.Attempts);
        }

        var nextAttempt = Clock.GetUtcNow().UtcDateTime.AddSeconds(Math.Min(OrderEmailPolicy.MaximumRetryDelaySeconds, OrderEmailPolicy.InitialRetryDelaySeconds * Math.Pow(2, Math.Min(email.Attempts, OrderEmailPolicy.MaximumRetryExponent))));

        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            await emails.CompleteAsync(unitOfWork, email.Id, leaseToken, status, nextAttempt);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }

        return true;
    }

    public async Task<PageResult<DTOs.Notifications.OrderEmail>> GetPageAsync(DTOs.Notifications.OrderEmailPageInput request)
    {
        var page = PageArguments.From(request, ListSortKeys.OrderEmails);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await emails.GetPageAsync(unitOfWork, page, request.Status);

        return rows.Map(row => Mapper.Map<Entities.Notifications.OrderEmailPageRecord, DTOs.Notifications.OrderEmail>(row));
    }

    public async Task<IReadOnlyList<DTOs.Notifications.OrderEmail>> GetRecentAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Notifications.OrderEmail>, IReadOnlyList<DTOs.Notifications.OrderEmail>>(await emails.GetRecentAsync(unitOfWork, OrderEmailPolicy.MaximumListSize));
    }

    public async Task RetryFailedAsync(Guid emailId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIf<ValidationAppException>(emailId == Guid.Empty || actorUserId == Guid.Empty, AppErrorCodes.Validation);
            Guard.ThrowIfNot<ConflictAppException>(await emails.RetryFailedAsync(unitOfWork, emailId, actorUserId), AppErrorCodes.Conflict);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Claims the next due email in a unit of work that commits before any SMTP work starts.</summary>
    /// <returns>The claimed email and its lease token, or a null email when none is due.</returns>
    private async Task<(Entities.Notifications.OrderEmail? Email, Guid LeaseToken)> ClaimNextAsync()
    {
        // The claim commits on its own, before any SMTP work, so the lease is held without an open transaction.
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            var leaseToken = unitOfWork.GeneratePrimaryKey();
            var email = await ClaimOrderEmailAndReadAsync(unitOfWork, leaseToken, OrderEmailPolicy.LeaseSeconds);

            await unitOfWork.Save();

            return (email, leaseToken);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Claims the next due email and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="leaseToken">Lease token written on the claimed email.</param>
    /// <param name="leaseSeconds">Lease length in seconds.</param>
    /// <returns>The claimed email, or null when none is due.</returns>
    private async Task<Entities.Notifications.OrderEmail?> ClaimOrderEmailAndReadAsync(IUnitOfWork unitOfWork, Guid leaseToken, int leaseSeconds)
    {
        var changed = await emails.ClaimAsync(unitOfWork, leaseToken, leaseSeconds);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await emails.GetClaimedAsync(unitOfWork, leaseToken));
    }
}
