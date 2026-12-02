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

namespace FreshCart.Service.Notifications;

public sealed class OrderNotificationService(
    IOrderEmailRepository emails,
    IOrderDocumentRepository documents,
    IIdGenerator idGenerator,
    IEmailSender sender,
    IOptions<SmtpOptions> options,
    ILogger<OrderNotificationService> logger) : IOrderNotificationService
{
    public async Task QueueAsync(Guid orderId, string title, string message, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var purchaser = await documents.GetRecipientAsync(orderId, cancellationToken)
            ?? throw new NotFoundAppException();
        var email = new OrderEmail
        {
            Id = idGenerator.NewId(),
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

        var leaseToken = idGenerator.NewId();
        var email = await emails.ClaimAsync(leaseToken, OrderEmailPolicy.LeaseSeconds, cancellationToken);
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
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            status = email.Attempts >= OrderEmailPolicy.MaximumAttempts ? OrderEmailPolicy.Failed : OrderEmailPolicy.Pending;
            logger.LogWarning(exception, "Email {EmailId} failed on attempt {Attempt}.", email.Id, email.Attempts);
        }

        var nextAttempt = DateTime.UtcNow.AddSeconds(Math.Min(3600, 30 * Math.Pow(2, Math.Min(email.Attempts, 7))));
        await emails.CompleteAsync(email.Id, leaseToken, status, nextAttempt, cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<OrderEmail>> GetRecentAsync(CancellationToken cancellationToken = default)
    {
        return await emails.GetRecentAsync(OrderEmailPolicy.MaximumListSize, cancellationToken);
    }
}

