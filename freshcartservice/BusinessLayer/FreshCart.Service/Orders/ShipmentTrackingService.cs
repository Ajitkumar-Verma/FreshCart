using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Text.Json;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IService.Notifications;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class ShipmentTrackingService(
    IShipmentTrackingRepository tracking,
    IOrderRepository orders,
    IShopRepository shops,
    IUnitOfWork unitOfWork,
    IOrderNotificationService notifications,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IShipmentTrackingService
{
    public async Task<Entities.Orders.ShipmentTracking> GetAsync(Guid shopId, Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureAccessAsync(shopId, shopOrderId, actorUserId, cancellationToken);

        return await tracking.GetAsync(shopOrderId, cancellationToken) ?? new Entities.Orders.ShipmentTracking
        {
            ShopOrderId = shopOrderId
        };
    }

    public async Task<Entities.Orders.ShipmentTracking> SetAsync(Guid shopId, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var shipment = await EnsureAccessAsync(shopId, shopOrderId, actorUserId, cancellationToken);
        request.CarrierName = Clean(request.CarrierName);
        request.TrackingReference = Clean(request.TrackingReference);
        request.TrackingUrl = Clean(request.TrackingUrl);
        request.DeliveryException = Clean(request.DeliveryException);
        request.DeliveryConfirmation = Clean(request.DeliveryConfirmation);
        if (request.TrackingUrl is not null && (!Uri.TryCreate(request.TrackingUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(uri.UserInfo)))
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            _ = await orders.GetByIdAsync(shipment.OrderId, null, cancellationToken) ?? throw new NotFoundAppException();

            shipment = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
            if (shipment.Status == OrderStatuses.Cancelled || request.DeliveryConfirmation is not null && shipment.Status != OrderStatuses.Delivered)
                throw new ConflictAppException(AppErrorCodes.ShipmentTrackingInvalid);
            var existing = await tracking.GetAsync(shopOrderId, cancellationToken);
            if (existing is not null && JsonSerializer.Serialize<Entities.Orders.ShipmentTrackingDetails>(existing) == JsonSerializer.Serialize(request))
            {
                await UnitOfWork.Save(cancellationToken);

                return existing;
            }

            var result = existing is null ? await CreateShipmentTrackingAndReadAsync(UnitOfWork.GeneratePrimaryKey(), shopOrderId, request, actorUserId, cancellationToken) : await UpdateShipmentTrackingAndReadAsync(shopOrderId, request, actorUserId, cancellationToken);

            var shop = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
            await notifications.QueueAsync(shipment.OrderId, OrderNotificationMessages.TrackingTitle, OrderNotificationMessages.TrackingBody, [shipment.OrderNumber, shop.Name], actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    private async Task<Entities.Orders.ShopOrderSummary> EnsureAccessAsync(Guid shopId, Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        var shipment = await orders.GetShopOrderAsync(shopOrderId, cancellationToken) ?? throw new NotFoundAppException();
        if (shipment.ShopId != shopId)
            throw new NotFoundAppException();

        return shipment;
    }

    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private async Task<Entities.Orders.ShipmentTracking> UpdateShipmentTrackingAndReadAsync(Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await tracking.GetAsync(shopOrderId, cancellationToken));

            var changed = await tracking.UpdateAsync(shopOrderId, request, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Orders.ShipmentTracking result = Guard.Found(await tracking.GetAsync(shopOrderId, cancellationToken));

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

    private async Task<Entities.Orders.ShipmentTracking> CreateShipmentTrackingAndReadAsync(Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await tracking.CreateAsync(id, shopOrderId, request, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Orders.ShipmentTracking result = Guard.Found(await tracking.GetAsync(shopOrderId, cancellationToken));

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
