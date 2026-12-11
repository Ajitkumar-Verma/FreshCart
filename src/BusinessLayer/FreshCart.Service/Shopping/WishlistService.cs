using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Catalog;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class WishlistService(
    IWishlistRepository wishlists,
    IProductService products,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IWishlistService
{
    public async Task<Entities.Shopping.Wishlist> SetReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (request.RepeatDays is < 1 or > 365 || !request.ReminderOn.HasValue && request.RepeatDays.HasValue || request.ReminderOn.HasValue && (request.ReminderOn.Value < today.AddDays(-1) || request.ReminderOn.Value > today.AddDays(366)))
            throw new ValidationAppException();
        await wishlists.SetReminderAsync(userId, wishlistId, request.ReminderOn, request.RepeatDays, null, false, cancellationToken);

        return await GetByIdAsync(userId, wishlistId, cancellationToken);
    }

    public async Task<Entities.Shopping.Wishlist> CompleteReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var list = await GetByIdAsync(userId, wishlistId, cancellationToken);
        if (!request.ReminderOn.HasValue)
            throw new ValidationAppException();
        if (list.ReminderOn != request.ReminderOn)
            return list;
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var basis = list.ReminderOn.Value > today ? list.ReminderOn.Value : today;
        var next = list.RepeatDays.HasValue ? basis.AddDays(list.RepeatDays.Value) : (DateOnly? )null;
        await wishlists.SetReminderAsync(userId, wishlistId, next, list.RepeatDays, request.ReminderOn, true, cancellationToken);

        return await GetByIdAsync(userId, wishlistId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await wishlists.GetAllAsync(userId, cancellationToken);
    }

    public async Task<Entities.Shopping.Wishlist> CreateAsync(Guid userId, DTOs.Shopping.WishlistInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var name = request.Name.Trim();
        if (await wishlists.GetByNameAsync(userId, name, cancellationToken)is not null)
            throw new ConflictAppException(AppErrorCodes.WishlistNameExists);
        var wishlistId = UnitOfWork.GeneratePrimaryKey();
        await wishlists.CreateAsync(wishlistId, userId, name, cancellationToken);

        return await GetByIdAsync(userId, wishlistId, cancellationToken);
    }

    public async Task<Entities.Shopping.Wishlist> GetByIdAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await wishlists.GetByIdAsync(userId, wishlistId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Shopping.Wishlist> UpdateAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        var name = request.Name.Trim();
        var existing = await wishlists.GetByNameAsync(userId, name, cancellationToken);
        if (existing is not null && existing.Id != wishlistId)
            throw new ConflictAppException(AppErrorCodes.WishlistNameExists);
        await wishlists.UpdateAsync(userId, wishlistId, name, cancellationToken);

        return await GetByIdAsync(userId, wishlistId, cancellationToken);
    }

    public async Task DeleteAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        if (!await wishlists.SoftDeleteAsync(userId, wishlistId, cancellationToken))
            throw new NotFoundAppException();
    }

    public async Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);

        return await wishlists.GetItemsAsync(wishlistId, cancellationToken);
    }

    public async Task AddItemAsync(Guid userId, Guid wishlistId, Guid productId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        _ = await products.GetByIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        var itemId = await wishlists.GetItemIdAsync(wishlistId, productId, cancellationToken);
        if (itemId.HasValue)
            await wishlists.RestoreItemAsync(wishlistId, productId, userId, cancellationToken);
        else
            await wishlists.CreateItemAsync(UnitOfWork.GeneratePrimaryKey(), wishlistId, productId, userId, cancellationToken);
    }

    public async Task RemoveItemAsync(Guid userId, Guid wishlistId, Guid productId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        if (!await wishlists.SoftDeleteItemAsync(wishlistId, productId, userId, cancellationToken))
            throw new NotFoundAppException();
    }

    public async Task UpdateItemQuantityAsync(Guid userId, Guid wishlistId, Guid productId, DTOs.Shopping.WishlistItemInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await GetByIdAsync(userId, wishlistId, cancellationToken);
        if (!await wishlists.UpdateItemQuantityAsync(wishlistId, productId, request.Quantity, userId, cancellationToken))
            throw new NotFoundAppException();
    }
}
