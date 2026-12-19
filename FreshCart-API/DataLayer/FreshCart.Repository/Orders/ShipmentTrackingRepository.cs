using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class ShipmentTrackingRepository : IShipmentTrackingRepository
{
    public async Task<Entities.Orders.ShipmentTracking?> GetAsync(IUnitOfWork unitOfWork, Guid shopOrderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.ShipmentTracking>(
            StoredProcedures.ShipmentsGet,
            new
            {
                ShopOrderId = shopOrderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShipmentsCreate,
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
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShipmentsUpdate,
            new
            {
                ShopOrderId = shopOrderId,
                request.CarrierName,
                request.TrackingReference,
                request.TrackingUrl,
                request.DeliveryException,
                request.DeliveryConfirmation,
                ActorUserId = actorUserId
            }
        );
    }
}
