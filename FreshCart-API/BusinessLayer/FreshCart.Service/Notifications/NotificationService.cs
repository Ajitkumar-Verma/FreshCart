using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Notifications;
using FreshCart.IRepository.Notifications;
using FreshCart.IService.Notifications;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Notifications;
public sealed class NotificationService(
    ICoreServices coreServices,
    INotificationRepository notifications
)
    : ServiceBase(coreServices), INotificationService
{
    public async Task<IReadOnlyList<DTOs.Notifications.UserNotification>> GetMineAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Notifications.UserNotification>, IReadOnlyList<DTOs.Notifications.UserNotification>>(await notifications.GetByUserAsync(unitOfWork, userId));
    }

    public async Task<DTOs.Notifications.UserNotification> MarkReadAsync(Guid notificationId, Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var result = await MarkReadNotificationAndReadAsync(unitOfWork, notificationId, userId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Notifications.UserNotification, DTOs.Notifications.UserNotification>(Guard.Found(result));
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid notificationId, Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            Guard.ThrowIfNot<NotFoundAppException>(await notifications.SoftDeleteAsync(unitOfWork, notificationId, userId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Marks a notification as read and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="notificationId">Notification to mark as read.</param>
    /// <param name="userId">Owner of the notification.</param>
    /// <returns>The updated notification, or null when nothing was changed.</returns>
    private async Task<Entities.Notifications.UserNotification?> MarkReadNotificationAndReadAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId)
    {
        _ = Guard.Found(await notifications.GetByIdAsync(unitOfWork, notificationId, userId));

        var changed = await notifications.MarkReadAsync(unitOfWork, notificationId, userId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await notifications.GetByIdAsync(unitOfWork, notificationId, userId));
    }

    public async Task<PageResult<DTOs.Notifications.UserNotification>> GetPageAsync(Guid userId, DTOs.Notifications.NotificationPageInput request)
    {
        var page = PageArguments.From(request, ListSortKeys.Notifications);
        var kind = Guard.OptionalTrimmed(request.Kind)?.ToLowerInvariant();
        Guard.ThrowIf<ValidationAppException>(kind is not null && !NotificationKinds.All.Contains(kind), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await notifications.GetPageAsync(unitOfWork, userId, page, request.Unread == true, kind, request.Since?.ToDateTime(TimeOnly.MinValue));

        return rows.Map(row => Mapper.Map<DTOs.Notifications.UserNotification>(row));
    }
}
