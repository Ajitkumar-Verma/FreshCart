using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;
using System.Globalization;

namespace FreshCart.Repository.Marketplace;
public sealed class DeliveryConfigurationRepository(IUnitOfWork unitOfWork) : IDeliveryConfigurationRepository
{
    public Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode, CancellationToken cancellationToken = default)
    {
        return QueryManyAsync<Entities.Marketplace.DeliveryZone>(StoredProcedure.MarketplaceDeliveryZoneGetByPostalCode, new { PostalCode = postalCode }, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return QueryManyAsync<Entities.Marketplace.DeliveryZone>(StoredProcedure.MarketplaceDeliveryZoneGetByBranch, new { ShopBranchId = branchId }, cancellationToken);
    }

    public Task<Entities.Marketplace.DeliveryZone?> GetZoneByIdAsync(Guid branchId, Guid zoneId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliveryZone>(StoredProcedure.MarketplaceDeliveryZoneGetById, new { ShopBranchId = branchId, ZoneId = zoneId }, cancellationToken);
    }

    public Task<Entities.Marketplace.DeliveryZone> CreateZoneAsync(Entities.Marketplace.DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliveryZone>(StoredProcedure.MarketplaceDeliveryZoneCreate, new { zone.Id, zone.ShopBranchId, zone.Name, zone.PostalCode, zone.DeliveryFee, zone.MinimumOrder, zone.IsActive, CreatedBy = actorUserId }, cancellationToken)!;
    }

    public Task<Entities.Marketplace.DeliveryZone?> UpdateZoneAsync(Entities.Marketplace.DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliveryZone>(StoredProcedure.MarketplaceDeliveryZoneUpdate, new { zone.Id, zone.ShopBranchId, zone.Name, zone.PostalCode, zone.DeliveryFee, zone.MinimumOrder, zone.IsActive, UpdatedBy = actorUserId }, cancellationToken);
    }

    public Task<bool> SoftDeleteZoneAsync(Guid branchId, Guid zoneId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<bool>(StoredProcedure.MarketplaceDeliveryZoneSoftDelete, new { ShopBranchId = branchId, ZoneId = zoneId, DeletedBy = actorUserId }, cancellationToken)!;
    }

    public Task<IReadOnlyList<Entities.Marketplace.DeliverySlot>> GetSlotsByBranchAsync(Guid branchId, CancellationToken cancellationToken = default)
    {
        return QueryManyAsync<Entities.Marketplace.DeliverySlot>(StoredProcedure.MarketplaceDeliverySlotGetByBranch, new { ShopBranchId = branchId }, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate, CancellationToken cancellationToken = default)
    {
        var parameters = new DynamicParameters();
        parameters.Add("ShopBranchId", branchId, DbType.Guid);
        parameters.Add("DeliveryDate", deliveryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), DbType.AnsiString, size: 10);

        return QueryManyAsync<Entities.Marketplace.DeliverySlotAvailability>(StoredProcedure.MarketplaceDeliverySlotGetAvailability, parameters, cancellationToken);
    }

    public Task<Entities.Marketplace.DeliverySlot?> GetSlotByIdAsync(Guid branchId, Guid slotId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliverySlot>(StoredProcedure.MarketplaceDeliverySlotGetById, new { ShopBranchId = branchId, SlotId = slotId }, cancellationToken);
    }

    public Task<Entities.Marketplace.DeliverySlot> CreateSlotAsync(Entities.Marketplace.DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliverySlot>(StoredProcedure.MarketplaceDeliverySlotCreate, new { slot.Id, slot.ShopBranchId, slot.StartsAt, slot.EndsAt, slot.Capacity, slot.IsActive, CreatedBy = actorUserId }, cancellationToken)!;
    }

    public Task<Entities.Marketplace.DeliverySlot?> UpdateSlotAsync(Entities.Marketplace.DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<Entities.Marketplace.DeliverySlot>(StoredProcedure.MarketplaceDeliverySlotUpdate, new { slot.Id, slot.ShopBranchId, slot.StartsAt, slot.EndsAt, slot.Capacity, slot.IsActive, UpdatedBy = actorUserId }, cancellationToken);
    }

    public Task<bool> SoftDeleteSlotAsync(Guid branchId, Guid slotId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return QuerySingleAsync<bool>(StoredProcedure.MarketplaceDeliverySlotSoftDelete, new { ShopBranchId = branchId, SlotId = slotId, DeletedBy = actorUserId }, cancellationToken)!;
    }

    private async Task<IReadOnlyList<T>> QueryManyAsync<T>(string procedure, object parameters, CancellationToken cancellationToken)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: procedure, parameters: parameters, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<T>(command)).AsList();
        }, cancellationToken);
    }

    private async Task<T?> QuerySingleAsync<T>(string procedure, object parameters, CancellationToken cancellationToken)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: procedure, parameters: parameters, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<T>(command);
        }, cancellationToken);
    }
}
