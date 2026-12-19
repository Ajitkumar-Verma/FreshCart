using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Inventory;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Inventory;
public class InventoryRepository : IInventoryRepository
{
    public async Task<bool> SetReorderLevelAsync(IUnitOfWork unitOfWork, Guid inventoryId, decimal reorderLevel, Guid actorUserId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.InventorySetReorderLevel,
            new
            {
                InventoryId = inventoryId,
                ReorderLevel = reorderLevel,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure) > 0;
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Inventory.InventoryItem>(
            StoredProcedures.InventoryGetByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Inventory.InventoryItem>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, bool lowStockOnly)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Inventory.InventoryItem>(unitOfWork, StoredProcedures.InventoryGetPage, page, new { ShopId = shopId, LowStockOnly = lowStockOnly });
    }

    public async Task<Entities.Inventory.InventoryItem?> GetByIdAsync(IUnitOfWork unitOfWork, Guid inventoryId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Inventory.InventoryItem>(
            StoredProcedures.InventoryGetById,
            new
            {
                InventoryId = inventoryId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Inventory.InventoryItem>(
            StoredProcedures.InventoryGetLowStockByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Inventory.InventoryItem?> GetByBranchAndVariantAsync(IUnitOfWork unitOfWork, Guid branchId, Guid productVariantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Inventory.InventoryItem>(
            StoredProcedures.InventoryGetByBranchAndVariant,
            new
            {
                ShopBranchId = branchId,
                ProductVariantId = productVariantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Guid id, Guid branchId, Guid productVariantId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.InventoryCreate,
            new
            {
                Id = id,
                ShopBranchId = branchId,
                ProductVariantId = productVariantId,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateQuantityAsync(IUnitOfWork unitOfWork, Guid inventoryId, decimal quantityChange, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.InventoryUpdateQuantity,
            new
            {
                InventoryId = inventoryId,
                QuantityChange = quantityChange,
                ChangedByUserId = actorUserId
            }
        );
    }

    public async Task CreateMovementAsync(IUnitOfWork unitOfWork, Guid movementId, Guid inventoryId, decimal quantityChange, string reason, string? notes, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.InventoryCreateStockMovement,
            new
            {
                Id = movementId,
                InventoryId = inventoryId,
                QuantityChange = quantityChange,
                Reason = reason,
                Notes = notes,
                ChangedByUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<PageResult<Entities.Inventory.LowStockPageRecord>> GetLowStockPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Inventory.LowStockPageRecord>(unitOfWork, StoredProcedures.InventoryGetLowStockPage, page, new { ShopId = shopId });
    }
}
