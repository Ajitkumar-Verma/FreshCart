using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Inventory;
using System.Data;

namespace FreshCart.Repository.Inventory;
public sealed class InventoryRepository(IUnitOfWork unitOfWork) : IInventoryRepository
{
    public async Task<bool> SetReorderLevelAsync(Guid inventoryId, decimal reorderLevel, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventorySetReorderLevel,
            parameters: new
            {
                InventoryId = inventoryId,
                ReorderLevel = reorderLevel,
                ActorUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteAsync(command) > 0;
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventoryGetByShop,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Inventory.InventoryItem>(command)).AsList();
    }

    public async Task<Entities.Inventory.InventoryItem?> GetByIdAsync(Guid inventoryId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventoryGetById,
            parameters: new
            {
                InventoryId = inventoryId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Inventory.InventoryItem>(command);
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventoryGetLowStockByShop,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Inventory.InventoryItem>(command)).AsList();
    }

    public async Task<Entities.Inventory.InventoryItem?> GetByBranchAndVariantAsync(Guid branchId, Guid productVariantId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventoryGetByBranchAndVariant,
            parameters: new
            {
                ShopBranchId = branchId,
                ProductVariantId = productVariantId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Inventory.InventoryItem>(command);
    }

    public async Task<bool> CreateAsync(Guid id, Guid branchId, Guid productVariantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.InventoryCreate,
            new
            {
                Id = id,
                ShopBranchId = branchId,
                ProductVariantId = productVariantId,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateQuantityAsync(Guid inventoryId, decimal quantityChange, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.InventoryUpdateQuantity,
            new
            {
                InventoryId = inventoryId,
                QuantityChange = quantityChange,
                ChangedByUserId = actorUserId
            },
            cancellationToken
        );
    }

    public async Task CreateMovementAsync(Guid movementId, Guid inventoryId, decimal quantityChange, string reason, string? notes, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.InventoryCreateStockMovement,
            parameters: new
            {
                Id = movementId,
                InventoryId = inventoryId,
                QuantityChange = quantityChange,
                Reason = reason,
                Notes = notes,
                ChangedByUserId = actorUserId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }
}
