using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Inventory;
/// <summary>Reads and manages branch stock and reorder levels.</summary>
public interface IInventoryService
{
    /// <summary>Sets a non-negative reorder threshold only within the actor’s authorized shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Inventory.InventoryItem> SetReorderLevelAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.ReorderLevelInput request, Guid actorUserId);

    /// <summary>Lists inventory for branches managed by the caller's selected shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, Guid actorUserId);

    /// <summary>Lists inventory rows at or below reorder level for the selected shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Inventory.InventoryItem>> GetLowStockAsync(Guid shopId, Guid actorUserId);

    /// <summary>Creates or updates one branch and variant stock quantity and records its stock movement.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Inventory.InventoryItem> AdjustAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.InventoryAdjustmentInput request, Guid actorUserId);

    /// <summary>Creates an inventory row for a branch and variant before its first quantity adjustment.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Inventory.InventoryItem> CreateAsync(Guid shopId, Guid branchId, Guid productVariantId, Guid actorUserId);
}
