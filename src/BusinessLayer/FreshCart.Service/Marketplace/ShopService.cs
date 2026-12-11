using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;

namespace FreshCart.Service.Marketplace;
public sealed class ShopService(
    IShopRepository shops,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IShopService
{
    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await shops.GetApprovedAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await shops.GetManagedByUserAsync(actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop> GetManagedByIdAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var shop = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return shop;
    }

    public async Task<Entities.Marketplace.Shop> CreateAsync(DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var shop = BuildShop(request, UnitOfWork.GeneratePrimaryKey());
        if (await shops.GetBySlugAsync(shop.Slug, cancellationToken)is not null)
            throw new ConflictAppException(AppErrorCodes.ShopSlugExists);
        shop.OwnerUserId = actorUserId;
        shop.Status = ShopStatus.PendingApproval;

        return await CreateShopAndReadAsync(shop, actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop> UpdateAsync(Guid shopId, DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var existing = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var shop = BuildShop(request, shopId);
        var slugOwner = await shops.GetBySlugAsync(shop.Slug, cancellationToken);
        if (slugOwner is not null && slugOwner.Id != shopId)
            throw new ConflictAppException(AppErrorCodes.ShopSlugExists);
        shop.OwnerUserId = existing.OwnerUserId;
        shop.Status = existing.Status;
        shop.PlatformFeePercent = existing.PlatformFeePercent;

        return await UpdateShopAndReadAsync(shop, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Marketplace.Shop> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (status is not ShopStatus.PendingApproval and not ShopStatus.Approved and not ShopStatus.Suspended)
            throw new ValidationAppException();

        return await SetShopStatusAndReadAsync(shopId, status, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Marketplace.Shop> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (platformFeePercent < PlatformFeeLimits.MinimumPercent || platformFeePercent > PlatformFeeLimits.MaximumPercent)
            throw new ValidationAppException();

        return await SetShopPlatformFeeAndReadAsync(shopId, platformFeePercent, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        if (!await shops.SoftDeleteAsync(shopId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private Entities.Marketplace.Shop BuildShop(DTOs.Marketplace.ShopInput request, Guid id)
    {
        var entity = mapper.Map<DTOs.Marketplace.ShopInput, Entities.Marketplace.Shop>(request);
        entity.Id = id;

        return entity;
    }

    private async Task<Entities.Marketplace.Shop> CreateShopAndReadAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await shops.CreateAsync(shop, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Marketplace.Shop result = Guard.Found(await shops.GetByIdAsync(shop.Id, cancellationToken));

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

    private async Task<Entities.Marketplace.Shop?> SetShopPlatformFeeAndReadAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await shops.GetByIdAsync(shopId, cancellationToken));

            var changed = await shops.SetPlatformFeeAsync(shopId, platformFeePercent, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.Shop? result = Guard.Found(await shops.GetByIdAsync(shopId, cancellationToken));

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

    private async Task<Entities.Marketplace.Shop?> UpdateShopAndReadAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await shops.GetByIdAsync(shop.Id, cancellationToken));

            var changed = await shops.UpdateAsync(shop, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.Shop? result = Guard.Found(await shops.GetByIdAsync(shop.Id, cancellationToken));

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

    private async Task<Entities.Marketplace.Shop?> SetShopStatusAndReadAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await shops.GetByIdAsync(shopId, cancellationToken));

            var changed = await shops.SetStatusAsync(shopId, status, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.Shop? result = Guard.Found(await shops.GetByIdAsync(shopId, cancellationToken));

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
