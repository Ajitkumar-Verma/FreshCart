using Dapper;
using System.Data;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;

public sealed class ShipmentTrackingRepository(IUnitOfWork unitOfWork) : IShipmentTrackingRepository
{
    public async Task<ShipmentTracking?> GetAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Shipments.Get,
                    parameters: new
                    {
                        ShopOrderId = shopOrderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<ShipmentTracking>(command);
            }, cancellationToken);
    }

    public async Task<ShipmentTracking> CreateAsync(Guid id, Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Shipments.Create,
                    parameters: new
                    {
                        Id = id,
                        ShopOrderId = shopOrderId,
                        request.CarrierName,
                        request.TrackingReference,
                        request.TrackingUrl,
                        request.DeliveryException,
                        request.DeliveryConfirmation,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ShipmentTracking>(command);
            }, cancellationToken);
    }

    public async Task<ShipmentTracking> UpdateAsync(Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Shipments.Update,
                    parameters: new
                    {
                        ShopOrderId = shopOrderId,
                        request.CarrierName,
                        request.TrackingReference,
                        request.TrackingUrl,
                        request.DeliveryException,
                        request.DeliveryConfirmation,
                        ActorUserId = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ShipmentTracking>(command);
            }, cancellationToken);
    }
}
