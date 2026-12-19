using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;
using System.Globalization;

namespace FreshCart.Repository.Marketplace;
public class DeliveryConfigurationRepository : IDeliveryConfigurationRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(IUnitOfWork unitOfWork, string postalCode)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.DeliveryZone>(
            StoredProcedures.MarketplaceDeliveryZoneGetByPostalCode,
            new
            {
                PostalCode = postalCode
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByBranchAsync(IUnitOfWork unitOfWork, Guid branchId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.DeliveryZone>(
            StoredProcedures.MarketplaceDeliveryZoneGetByBranch,
            new
            {
                ShopBranchId = branchId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Marketplace.DeliveryZone?> GetZoneByIdAsync(IUnitOfWork unitOfWork, Guid branchId, Guid zoneId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.DeliveryZone>(
            StoredProcedures.MarketplaceDeliveryZoneGetById,
            new
            {
                ShopBranchId = branchId,
                ZoneId = zoneId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateZoneAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliveryZoneCreate,
            new
            {
                zone.Id,
                zone.ShopBranchId,
                zone.Name,
                zone.PostalCode,
                zone.DeliveryFee,
                zone.MinimumOrder,
                zone.IsActive,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateZoneAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliveryZoneUpdate,
            new
            {
                zone.Id,
                zone.ShopBranchId,
                zone.Name,
                zone.PostalCode,
                zone.DeliveryFee,
                zone.MinimumOrder,
                zone.IsActive,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteZoneAsync(IUnitOfWork unitOfWork, Guid branchId, Guid zoneId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliveryZoneSoftDelete,
            new
            {
                ShopBranchId = branchId,
                ZoneId = zoneId,
                DeletedBy = actorUserId
            }
        );
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliverySlot>> GetSlotsByBranchAsync(IUnitOfWork unitOfWork, Guid branchId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.DeliverySlot>(
            StoredProcedures.MarketplaceDeliverySlotGetByBranch,
            new
            {
                ShopBranchId = branchId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(IUnitOfWork unitOfWork, Guid branchId, DateOnly deliveryDate)
    {
        var parameters = new DynamicParameters();
        parameters.Add("ShopBranchId", branchId, DbType.Guid);
        parameters.Add("DeliveryDate", deliveryDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), DbType.AnsiString, size: 10);

        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.DeliverySlotAvailability>(
            StoredProcedures.MarketplaceDeliverySlotGetAvailability,
            parameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Marketplace.DeliverySlot?> GetSlotByIdAsync(IUnitOfWork unitOfWork, Guid branchId, Guid slotId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.DeliverySlot>(
            StoredProcedures.MarketplaceDeliverySlotGetById,
            new
            {
                ShopBranchId = branchId,
                SlotId = slotId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateSlotAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliverySlotCreate,
            new
            {
                slot.Id,
                slot.ShopBranchId,
                slot.StartsAt,
                slot.EndsAt,
                slot.Capacity,
                slot.IsActive,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateSlotAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliverySlotUpdate,
            new
            {
                slot.Id,
                slot.ShopBranchId,
                slot.StartsAt,
                slot.EndsAt,
                slot.Capacity,
                slot.IsActive,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteSlotAsync(IUnitOfWork unitOfWork, Guid branchId, Guid slotId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceDeliverySlotSoftDelete,
            new
            {
                ShopBranchId = branchId,
                SlotId = slotId,
                DeletedBy = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Marketplace.DeliveryZonePageRecord>> GetZonePageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid branchId, bool? isActive)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.DeliveryZonePageRecord>(unitOfWork, StoredProcedures.MarketplaceDeliveryZoneGetPage, page, new { ShopBranchId = branchId, IsActive = isActive });
    }

    public Task<PageResult<Entities.Marketplace.DeliverySlotPageRecord>> GetSlotPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid branchId, bool? isActive)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.DeliverySlotPageRecord>(unitOfWork, StoredProcedures.MarketplaceDeliverySlotGetPage, page, new { ShopBranchId = branchId, IsActive = isActive });
    }
}
