using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;

namespace FreshCart.Service.Marketplace;
public sealed class ShopService(IShopRepository shops, IUnitOfWork unitOfWork) : IShopService
{
    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(CancellationToken cancellationToken = default)
    {
        return await shops.GetApprovedAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await shops.GetManagedByUserAsync(actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop> GetManagedByIdAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var shop = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);

        return shop;
    }

    public async Task<Entities.Marketplace.Shop> CreateAsync(DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var shop = Map(request, unitOfWork.CreatePrimaryKey());
        if (await shops.GetBySlugAsync(shop.Slug, cancellationToken)is not null)
            throw new ConflictAppException(AppErrorCodes.ShopSlugExists);
        shop.OwnerUserId = actorUserId;
        shop.Status = ShopStatus.PendingApproval;

        return await shops.CreateAsync(shop, actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop> UpdateAsync(Guid shopId, DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var existing = await shops.GetByIdAsync(shopId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        var shop = Map(request, shopId);
        var slugOwner = await shops.GetBySlugAsync(shop.Slug, cancellationToken);
        if (slugOwner is not null && slugOwner.Id != shopId)
            throw new ConflictAppException(AppErrorCodes.ShopSlugExists);
        shop.OwnerUserId = existing.OwnerUserId;
        shop.Status = existing.Status;
        shop.PlatformFeePercent = existing.PlatformFeePercent;

        return await shops.UpdateAsync(shop, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Marketplace.Shop> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (status is not ShopStatus.PendingApproval and not ShopStatus.Approved and not ShopStatus.Suspended)
            throw new ValidationAppException();

        return await shops.SetStatusAsync(shopId, status, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Marketplace.Shop> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (platformFeePercent < PlatformFeeLimits.MinimumPercent || platformFeePercent > PlatformFeeLimits.MaximumPercent)
            throw new ValidationAppException();

        return await shops.SetPlatformFeeAsync(shopId, platformFeePercent, actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureCanManageAsync(shopId, actorUserId, cancellationToken);
        if (!await shops.SoftDeleteAsync(shopId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static Entities.Marketplace.Shop Map(DTOs.Marketplace.ShopInput request, Guid id)
    {
        return new()
        {
            Id = id,
            Name = request.Name.Trim(),
            Slug = request.Slug.Trim().ToLowerInvariant(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim()
        };
    }
}
