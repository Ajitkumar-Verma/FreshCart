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
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShipmentsGet,
            parameters: new
            {
                ShopOrderId = shopOrderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.ShipmentTracking>(command);
    }

    public async Task<bool> CreateAsync(Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShipmentsCreate,
            new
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
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShipmentsUpdate,
            new
            {
                ShopOrderId = shopOrderId,
                request.CarrierName,
                request.TrackingReference,
                request.TrackingUrl,
                request.DeliveryException,
                request.DeliveryConfirmation,
                ActorUserId = actorUserId
            },
            cancellationToken
        );
    }
}
