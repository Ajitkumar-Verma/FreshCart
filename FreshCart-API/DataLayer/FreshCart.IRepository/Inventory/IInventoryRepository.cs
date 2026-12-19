using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;
namespace FreshCart.IRepository.Inventory;
public interface IInventoryRepository
{
    /// <summary>Sets one inventory row reorder threshold and preserves its quantity.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="reorderLevel">Reorder Level.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SetReorderLevelAsync(IUnitOfWork unitOfWork, Guid inventoryId, decimal reorderLevel, Guid actorUserId);

    /// <summary>Lists inventory for all active branches of a shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Returns one page of the stock rows of a shop with the total number of matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked page, query and sort values.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="lowStockOnly">True to return only rows at or below their reorder level.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Inventory.InventoryItem>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, bool lowStockOnly);

    /// <summary>Lists active inventory rows at or below reorder level for a shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Finds an active inventory row by identifier.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem?> GetByIdAsync(IUnitOfWork unitOfWork, Guid inventoryId);

    /// <summary>Finds an active inventory row for one branch and product variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Inventory.InventoryItem?> GetByBranchAndVariantAsync(IUnitOfWork unitOfWork, Guid branchId, Guid productVariantId);

    /// <summary>Creates an empty inventory row for a branch and variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="id">Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Guid id, Guid branchId, Guid productVariantId, Guid actorUserId);

    /// <summary>Applies a signed quantity change and returns whether stock constraints allowed it.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="quantityChange">Quantity Change.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateQuantityAsync(IUnitOfWork unitOfWork, Guid inventoryId, decimal quantityChange, Guid actorUserId);

    /// <summary>Records one quantity movement with its reason and notes.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="movementId">Movement Id.</param>
    /// <param name="inventoryId">Inventory Id.</param>
    /// <param name="quantityChange">Quantity Change.</param>
    /// <param name="reason">Reason.</param>
    /// <param name="notes">Notes.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateMovementAsync(IUnitOfWork unitOfWork, Guid movementId, Guid inventoryId, decimal quantityChange, string reason, string? notes, Guid actorUserId);

    /// <summary>Returns one page of stock rows at or below their reorder level for a shop, searched by product, unit or branch name.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="shopId">shopId.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Inventory.LowStockPageRecord>> GetLowStockPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId);
}
