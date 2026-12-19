using FreshCart.Common.Contracts;
using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Inventory;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Inventory;
using FreshCart.Service.Common;

namespace FreshCart.Service.Inventory;
public sealed class InventoryService(
    ICoreServices coreServices,
    IInventoryRepository inventory,
    IShopRepository shops,
    IShopBranchRepository branches,
    IProductRepository products) : ServiceBase(coreServices), IInventoryService
{
    public async Task<DTOs.Inventory.InventoryItem> SetReorderLevelAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.ReorderLevelInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var item = Guard.Found(await inventory.GetByIdAsync(unitOfWork, inventoryId));
            Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, item.ShopBranchId) is null, AppErrorCodes.NotFound);
            Guard.ThrowIf<ValidationAppException>(request.ReorderLevel < 0 || request.ReorderLevel > 999999999m, AppErrorCodes.Validation);

            Guard.ThrowIfNot<NotFoundAppException>(await inventory.SetReorderLevelAsync(unitOfWork, inventoryId, request.ReorderLevel, actorUserId), AppErrorCodes.NotFound);

            var result = Guard.Found(await inventory.GetByIdAsync(unitOfWork, inventoryId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Inventory.InventoryItem>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Inventory.InventoryItem>>(await inventory.GetByShopAsync(unitOfWork, shopId));
    }

    public async Task<PageResult<DTOs.Inventory.InventoryItem>> GetPageAsync(Guid shopId, DTOs.Inventory.InventoryPageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.Inventory);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var rows = await inventory.GetPageAsync(unitOfWork, page, shopId, request.LowStockOnly);

        return rows.Map(Mapper.Map<DTOs.Inventory.InventoryItem>);
    }

    public async Task<IReadOnlyList<DTOs.Inventory.InventoryItem>> GetLowStockAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Inventory.InventoryItem>>(await inventory.GetLowStockByShopAsync(unitOfWork, shopId));
    }

    public async Task<DTOs.Inventory.InventoryItem> CreateAsync(Guid shopId, Guid branchId, Guid productVariantId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);
            Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, branchId) is null, AppErrorCodes.NotFound);

            var productId = await products.GetProductIdByVariantIdAsync(unitOfWork, productVariantId);

            var product = productId.HasValue ? await products.GetForManagementAsync(unitOfWork, productId.Value) : null;
            Guard.ThrowIf<NotFoundAppException>(product is null || product.ShopId != shopId, AppErrorCodes.NotFound);

            var existing = await inventory.GetByBranchAndVariantAsync(unitOfWork, branchId, productVariantId);
            Guard.ThrowIf<ConflictAppException>(existing is not null, AppErrorCodes.InventoryAlreadyExists);

            var result = await CreateInventoryAndReadAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), branchId, productVariantId, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Inventory.InventoryItem>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Inventory.InventoryItem> AdjustAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.InventoryAdjustmentInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var current = Guard.Found(await inventory.GetByIdAsync(unitOfWork, inventoryId));
            Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, current.ShopBranchId) is null, AppErrorCodes.NotFound);

            var reason = request.Reason.Trim();
            Guard.ThrowIf<ValidationAppException>(reason.Length == 0 || request.Quantity == 0, AppErrorCodes.Validation);

            var changed = await inventory.UpdateQuantityAsync(unitOfWork, inventoryId, request.Quantity, actorUserId);
            Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.InventoryAdjustmentConflict);

            await inventory.CreateMovementAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), inventoryId, request.Quantity, reason, request.Notes?.Trim(), actorUserId);

            var result = Guard.Found(await inventory.GetByIdAsync(unitOfWork, inventoryId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Inventory.InventoryItem>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the actor can manage the shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being managed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureCanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Creates an inventory row and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="id">The new inventory identifier.</param>
    /// <param name="branchId">The branch holding the stock.</param>
    /// <param name="productVariantId">The product variant.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created inventory item.</returns>
    private async Task<Entities.Inventory.InventoryItem> CreateInventoryAndReadAsync(IUnitOfWork unitOfWork, Guid id, Guid branchId, Guid productVariantId, Guid actorUserId)
    {
        var changed = await inventory.CreateAsync(unitOfWork, id, branchId, productVariantId, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await inventory.GetByIdAsync(unitOfWork, id));
    }

    public async Task<PageResult<DTOs.Inventory.InventoryItem>> GetLowStockPageAsync(Guid shopId, SortablePageRequest request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.LowStock);
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        var rows = await inventory.GetLowStockPageAsync(unitOfWork, page, shopId);

        return rows.Map(row => Mapper.Map<DTOs.Inventory.InventoryItem>(row));
    }
}
