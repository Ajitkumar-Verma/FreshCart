using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Inventory;
public interface IInventoryService
{
    /// <summary>Sets a non-negative reorder threshold only within the actor’s authorized shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem> SetReorderLevelAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.ReorderLevelInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists inventory for branches managed by the caller's selected shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists inventory rows at or below reorder level for the selected shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates or updates one branch and variant stock quantity and records its stock movement.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem> AdjustAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.InventoryAdjustmentInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates an inventory row for a branch and variant before its first quantity adjustment.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem> CreateAsync(Guid shopId, Guid branchId, Guid productVariantId, Guid actorUserId, CancellationToken cancellationToken = default);
}
