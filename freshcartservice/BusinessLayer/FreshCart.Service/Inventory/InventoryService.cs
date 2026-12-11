using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Inventory;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Inventory;

namespace FreshCart.Service.Inventory;
public sealed class InventoryService(
    IInventoryRepository inventory,
    IShopRepository shops,
    IShopBranchRepository branches,
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IInventoryService
{
    public async Task<Entities.Inventory.InventoryItem> SetReorderLevelAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.ReorderLevelInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var item = await inventory.GetByIdAsync(inventoryId, cancellationToken) ?? throw new NotFoundAppException();
        if (await branches.GetByIdAsync(shopId, item.ShopBranchId, cancellationToken)is null)
            throw new NotFoundAppException();
        if (request.ReorderLevel < 0 || request.ReorderLevel > 999999999m)
            throw new ValidationAppException();
        if (!await inventory.SetReorderLevelAsync(inventoryId, request.ReorderLevel, actorUserId, cancellationToken))
            throw new NotFoundAppException();

        return await inventory.GetByIdAsync(inventoryId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetByShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return await inventory.GetByShopAsync(shopId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Inventory.InventoryItem>> GetLowStockAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return await inventory.GetLowStockByShopAsync(shopId, cancellationToken);
    }

    public async Task<Entities.Inventory.InventoryItem> CreateAsync(Guid shopId, Guid branchId, Guid productVariantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        if (await branches.GetByIdAsync(shopId, branchId, cancellationToken)is null)
            throw new NotFoundAppException();
        var productId = await products.GetProductIdByVariantIdAsync(productVariantId, cancellationToken);

        var product = productId.HasValue ? await products.GetForManagementAsync(productId.Value, cancellationToken) : null;
        if (product is null || product.ShopId != shopId)
            throw new NotFoundAppException();
        var existing = await inventory.GetByBranchAndVariantAsync(branchId, productVariantId, cancellationToken);
        if (existing is not null)
            throw new ConflictAppException(AppErrorCodes.InventoryAlreadyExists);

        return await CreateInventoryAndReadAsync(UnitOfWork.GeneratePrimaryKey(), branchId, productVariantId, actorUserId, cancellationToken);
    }

    public async Task<Entities.Inventory.InventoryItem> AdjustAsync(Guid shopId, Guid inventoryId, DTOs.Inventory.InventoryAdjustmentInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var current = await inventory.GetByIdAsync(inventoryId, cancellationToken) ?? throw new NotFoundAppException();
        if (await branches.GetByIdAsync(shopId, current.ShopBranchId, cancellationToken)is null)
            throw new NotFoundAppException();
        var reason = request.Reason.Trim();
        if (reason.Length == 0 || request.Quantity == 0)
            throw new ValidationAppException();
        await UnitOfWork.BeginAsync(cancellationToken: cancellationToken);
        try
        {
            var changed = await inventory.UpdateQuantityAsync(inventoryId, request.Quantity, actorUserId, cancellationToken);
            if (!changed)
                throw new ConflictAppException(AppErrorCodes.InventoryAdjustmentConflict);
            await inventory.CreateMovementAsync(UnitOfWork.GeneratePrimaryKey(), inventoryId, request.Quantity, reason, request.Notes?.Trim(), actorUserId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        return await inventory.GetByIdAsync(inventoryId, cancellationToken) ?? throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private async Task<Entities.Inventory.InventoryItem> CreateInventoryAndReadAsync(Guid id, Guid branchId, Guid productVariantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await inventory.CreateAsync(id, branchId, productVariantId, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Inventory.InventoryItem result = Guard.Found(await inventory.GetByIdAsync(id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
