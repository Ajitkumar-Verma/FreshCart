using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class ShipmentTrackingRepository(IUnitOfWork unitOfWork) : IShipmentTrackingRepository
{
    public async Task<Entities.Orders.ShipmentTracking?> GetAsync(Guid shopOrderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShipmentsGet, parameters: new { ShopOrderId = shopOrderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Orders.ShipmentTracking>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Orders.ShipmentTracking> CreateAsync(Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShipmentsCreate, parameters: new { Id = id, ShopOrderId = shopOrderId, request.CarrierName, request.TrackingReference, request.TrackingUrl, request.DeliveryException, request.DeliveryConfirmation, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Orders.ShipmentTracking>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Orders.ShipmentTracking> UpdateAsync(Guid shopOrderId, Entities.Orders.ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShipmentsUpdate, parameters: new { ShopOrderId = shopOrderId, request.CarrierName, request.TrackingReference, request.TrackingUrl, request.DeliveryException, request.DeliveryConfirmation, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Orders.ShipmentTracking>(command);
        }, cancellationToken);
    }
}
