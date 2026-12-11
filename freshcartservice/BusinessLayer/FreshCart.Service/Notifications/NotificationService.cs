using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Notifications;
using FreshCart.IRepository.Notifications;
using FreshCart.IService.Notifications;

namespace FreshCart.Service.Notifications;
public sealed class NotificationService(
    INotificationRepository notifications,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), INotificationService
{
    public async Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await notifications.GetByUserAsync(userId, cancellationToken);
    }

    public async Task<Entities.Notifications.UserNotification> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await MarkReadNotificationAndReadAsync(notificationId, userId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await notifications.SoftDeleteAsync(notificationId, userId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task<Entities.Notifications.UserNotification?> MarkReadNotificationAndReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await notifications.GetByIdAsync(notificationId, userId, cancellationToken));

            var changed = await notifications.MarkReadAsync(notificationId, userId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Notifications.UserNotification? result = Guard.Found(await notifications.GetByIdAsync(notificationId, userId, cancellationToken));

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
