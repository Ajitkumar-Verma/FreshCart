using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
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
    ICoreServices coreServices,
    IShipmentTrackingRepository tracking,
    IOrderRepository orders,
    IShopRepository shops,
    IOrderNotificationService notifications
)
    : ServiceBase(coreServices), IShipmentTrackingService
{
    public async Task<DTOs.Orders.ShipmentTracking> GetAsync(Guid shopId, Guid shopOrderId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureAccessAsync(unitOfWork, shopId, shopOrderId, actorUserId);

        var current = await tracking.GetAsync(unitOfWork, shopOrderId) ?? new Entities.Orders.ShipmentTracking
        {
            ShopOrderId = shopOrderId
        };

        return Mapper.Map<DTOs.Orders.ShipmentTracking>(current);
    }

    public async Task<DTOs.Orders.ShipmentTracking> SetAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.ShipmentTrackingInput input, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var request = Mapper.Map<Entities.Orders.ShipmentTrackingDetails>(input);
            var shipment = await EnsureAccessAsync(unitOfWork, shopId, shopOrderId, actorUserId);

            request.CarrierName = Clean(request.CarrierName);
            request.TrackingReference = Clean(request.TrackingReference);
            request.TrackingUrl = Clean(request.TrackingUrl);
            request.DeliveryException = Clean(request.DeliveryException);
            request.DeliveryConfirmation = Clean(request.DeliveryConfirmation);
            Guard.ThrowIf<ValidationAppException>(request.TrackingUrl is not null && (!Uri.TryCreate(request.TrackingUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https") || !string.IsNullOrEmpty(uri.UserInfo)), AppErrorCodes.Validation);

            _ = Guard.Found(await orders.GetByIdAsync(unitOfWork, shipment.OrderId, null));

            shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
            Guard.ThrowIf<ConflictAppException>(shipment.Status == OrderStatuses.Cancelled || request.DeliveryConfirmation is not null && shipment.Status != OrderStatuses.Delivered, AppErrorCodes.ShipmentTrackingInvalid);

            var existing = await tracking.GetAsync(unitOfWork, shopOrderId);
            if (existing is not null && JsonSerializer.Serialize<Entities.Orders.ShipmentTrackingDetails>(existing) == JsonSerializer.Serialize(request))
            {
                await unitOfWork.Save();

                return Mapper.Map<DTOs.Orders.ShipmentTracking>(existing);
            }

            var result = existing is null
                ? await CreateShipmentTrackingAndReadAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), shopOrderId, request, actorUserId)
                : await UpdateShipmentTrackingAndReadAsync(unitOfWork, shopOrderId, request, actorUserId);

            var shop = Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));

            await notifications.QueueAsync(unitOfWork, shipment.OrderId, OrderNotificationMessages.TrackingTitle, OrderNotificationMessages.TrackingBody, [shipment.OrderNumber, shop.Name], actorUserId);

            var resultDto = Mapper.Map<DTOs.Orders.ShipmentTracking>(result);

            await unitOfWork.Save();

            return resultDto;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Confirms the actor can manage the shop and that the shop order belongs to it.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop that must own the shop order.</param>
    /// <param name="shopOrderId">Shop order being accessed.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>The shop order summary.</returns>
    private async Task<Entities.Orders.ShopOrderSummary> EnsureAccessAsync(IUnitOfWork unitOfWork, Guid shopId, Guid shopOrderId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        var shipment = Guard.Found(await orders.GetShopOrderAsync(unitOfWork, shopOrderId));
        Guard.ThrowIf<NotFoundAppException>(shipment.ShopId != shopId, AppErrorCodes.NotFound);

        return shipment;
    }

    /// <summary>Trims a value and turns blank text into null.</summary>
    /// <param name="value">Value to clean.</param>
    /// <returns>The trimmed value, or null when blank.</returns>
    private static string? Clean(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    /// <summary>Updates shipment tracking and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopOrderId">Shop order being tracked.</param>
    /// <param name="request">Tracking details.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>The updated tracking record.</returns>
    private async Task<Entities.Orders.ShipmentTracking> UpdateShipmentTrackingAndReadAsync(IUnitOfWork unitOfWork, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId)
    {
        _ = Guard.Found(await tracking.GetAsync(unitOfWork, shopOrderId));

        var changed = await tracking.UpdateAsync(unitOfWork, shopOrderId, request, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await tracking.GetAsync(unitOfWork, shopOrderId));
    }

    /// <summary>Creates shipment tracking and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="id">Primary key of the new tracking record.</param>
    /// <param name="shopOrderId">Shop order being tracked.</param>
    /// <param name="request">Tracking details.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <returns>The created tracking record.</returns>
    private async Task<Entities.Orders.ShipmentTracking> CreateShipmentTrackingAndReadAsync(IUnitOfWork unitOfWork, Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId)
    {
        var changed = await tracking.CreateAsync(unitOfWork, id, shopOrderId, request, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await tracking.GetAsync(unitOfWork, shopOrderId));
    }
}
