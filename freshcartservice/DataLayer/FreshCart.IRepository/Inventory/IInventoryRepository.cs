using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Inventory;
public interface IInventoryRepository
{
    /// <summary>Sets one inventory row reorder threshold and preserves its quantity.</summary>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="reorderLevel">Reorder Level.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SetReorderLevelAsync(Guid inventoryId, decimal reorderLevel, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists inventory for all active branches of a shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Lists active inventory rows at or below reorder level for a shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Finds an active inventory row by identifier.</summary>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem?> GetByIdAsync(Guid inventoryId, CancellationToken cancellationToken = default);

    /// <summary>Finds an active inventory row for one branch and product variant.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem?> GetByBranchAndVariantAsync(Guid branchId, Guid productVariantId, CancellationToken cancellationToken = default);

    /// <summary>Creates an empty inventory row for a branch and variant.</summary>
    /// <param name="id">Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Guid id, Guid branchId, Guid productVariantId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Applies a signed quantity change and returns whether stock constraints allowed it.</summary>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="quantityChange">Quantity Change.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateQuantityAsync(Guid inventoryId, decimal quantityChange, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Records one quantity movement with its reason and notes.</summary>
    /// <param name="movementId">Movement Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="quantityChange">Quantity Change.</param>
    /// <param name="reason">Reason.</param>
    /// <param name="notes">Notes.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateMovementAsync(Guid movementId, Guid inventoryId, decimal quantityChange, string reason, string? notes, Guid actorUserId, CancellationToken cancellationToken = default);
}
