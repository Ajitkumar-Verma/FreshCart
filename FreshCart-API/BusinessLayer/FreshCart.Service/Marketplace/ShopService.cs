using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;
using FreshCart.Service.Common;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Marketplace;
public sealed class ShopService(ICoreServices coreServices, IShopRepository shops) : ServiceBase(coreServices), IShopService
{
    public async Task<IReadOnlyList<DTOs.Marketplace.Shop>> GetApprovedAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.Shop>>(await shops.GetApprovedAsync(unitOfWork));
    }

    public async Task<IReadOnlyList<DTOs.Marketplace.Shop>> GetManagedAsync(Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.Shop>>(await shops.GetManagedByUserAsync(unitOfWork, actorUserId));
    }

    public async Task<DTOs.Marketplace.Shop> GetManagedByIdAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var shop = Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));
        await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<DTOs.Marketplace.Shop>(shop);
    }

    public async Task<DTOs.Marketplace.Shop> CreateAsync(DTOs.Marketplace.ShopInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var shop = BuildShop(request, unitOfWork.GeneratePrimaryKey());
            Guard.ThrowIf<ConflictAppException>(await shops.GetBySlugAsync(unitOfWork, shop.Slug) is not null, AppErrorCodes.ShopSlugExists);

            shop.OwnerUserId = actorUserId;
            shop.Status = ShopStatus.PendingApproval;

            var result = await CreateShopAndReadAsync(unitOfWork, shop, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.Shop>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.Shop> UpdateAsync(Guid shopId, DTOs.Marketplace.ShopInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var existing = Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            var shop = BuildShop(request, shopId);
            var slugOwner = await shops.GetBySlugAsync(unitOfWork, shop.Slug);
            Guard.ThrowIf<ConflictAppException>(slugOwner is not null && slugOwner.Id != shopId, AppErrorCodes.ShopSlugExists);

            shop.OwnerUserId = existing.OwnerUserId;
            shop.Status = existing.Status;
            shop.PlatformFeePercent = existing.PlatformFeePercent;

            var result = Guard.Found(await UpdateShopAndReadAsync(unitOfWork, shop, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.Shop>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.Shop> SetStatusAsync(Guid shopId, byte status, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(status is not ShopStatus.PendingApproval and not ShopStatus.Approved and not ShopStatus.Suspended, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var result = Guard.Found(await SetShopStatusAndReadAsync(unitOfWork, shopId, status, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.Shop>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.Shop> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(platformFeePercent < PlatformFeeLimits.MinimumPercent || platformFeePercent > PlatformFeeLimits.MaximumPercent, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var result = Guard.Found(await SetShopPlatformFeeAndReadAsync(unitOfWork, shopId, platformFeePercent, actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.Shop>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureCanManageAsync(unitOfWork, shopId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await shops.SoftDeleteAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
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

    /// <summary>Maps a shop request to an entity.</summary>
    /// <param name="request">The shop request.</param>
    /// <param name="id">The shop identifier.</param>
    /// <returns>The shop entity.</returns>
    private Entities.Marketplace.Shop BuildShop(DTOs.Marketplace.ShopInput request, Guid id)
    {
        var entity = Mapper.Map<DTOs.Marketplace.ShopInput, Entities.Marketplace.Shop>(request);
        entity.Id = id;

        return entity;
    }

    /// <summary>Creates a shop and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shop">The shop to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created shop.</returns>
    private async Task<Entities.Marketplace.Shop> CreateShopAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId)
    {
        var changed = await shops.CreateAsync(unitOfWork, shop, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await shops.GetByIdAsync(unitOfWork, shop.Id));
    }

    /// <summary>Changes the platform fee and reads the shop back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop to change.</param>
    /// <param name="platformFeePercent">The new platform fee percentage.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The changed shop, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.Shop?> SetShopPlatformFeeAndReadAsync(IUnitOfWork unitOfWork, Guid shopId, decimal platformFeePercent, Guid actorUserId)
    {
        Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));

        var changed = await shops.SetPlatformFeeAsync(unitOfWork, shopId, platformFeePercent, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));
    }

    /// <summary>Updates a shop and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shop">The shop values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated shop, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.Shop?> UpdateShopAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId)
    {
        Guard.Found(await shops.GetByIdAsync(unitOfWork, shop.Id));

        var changed = await shops.UpdateAsync(unitOfWork, shop, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await shops.GetByIdAsync(unitOfWork, shop.Id));
    }

    /// <summary>Changes the approval status and reads the shop back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop to change.</param>
    /// <param name="status">The new status.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The changed shop, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.Shop?> SetShopStatusAndReadAsync(IUnitOfWork unitOfWork, Guid shopId, byte status, Guid actorUserId)
    {
        Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));

        var changed = await shops.SetStatusAsync(unitOfWork, shopId, status, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await shops.GetByIdAsync(unitOfWork, shopId));
    }

    public async Task<PageResult<DTOs.Marketplace.Shop>> GetApprovedPageAsync(SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.ApprovedShops);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await shops.GetApprovedPageAsync(unitOfWork, page);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.Shop>(row));
    }

    public async Task<PageResult<DTOs.Marketplace.Shop>> GetManagedPageAsync(DTOs.Marketplace.ManagedShopPageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.Shops);
        Guard.ThrowIf<ValidationAppException>(request.Status is > ShopStatus.Suspended, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await shops.GetManagedPageAsync(unitOfWork, page, actorUserId, request.Status);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.Shop>(row));
    }
}
