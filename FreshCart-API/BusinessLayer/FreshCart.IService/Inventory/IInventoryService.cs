using FreshCart.Common.Contracts;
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

    /// <summary>Returns one page of the stock rows of a shop, searched, filtered to low stock when asked and sorted by an allowed key.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Page, page size, query, sort, direction and the low-stock filter.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The page with the total number of matching rows.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key or the direction are not allowed.</exception>
    /// <exception cref="FreshCart.Common.Exceptions.ForbiddenAppException">The actor cannot manage the shop.</exception>
    Task<PageResult<DTOs.Inventory.InventoryItem>> GetPageAsync(Guid shopId, DTOs.Inventory.InventoryPageInput request, Guid actorUserId);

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

    /// <summary>Pages the stock rows at or below their reorder level for a managed shop, with search and sorting.</summary>
    /// <param name="shopId">shopId.</param>
    /// <param name="request">The validated-by-service page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Inventory.InventoryItem>> GetLowStockPageAsync(Guid shopId, SortablePageRequest request, Guid actorUserId);
}
