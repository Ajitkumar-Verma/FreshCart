using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Catalog;
using FreshCart.IService.Shopping;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Shopping;

public sealed class WishlistService(ICoreServices coreServices, IWishlistRepository wishlists, IProductService products) : ServiceBase(coreServices), IWishlistService
{
    public async Task<DTOs.Shopping.Wishlist> SetReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            var today = DateOnly.FromDateTime(Clock.GetUtcNow().UtcDateTime);
            Guard.ThrowIf<ValidationAppException>(request.RepeatDays is < 1 or > 365 || !request.ReminderOn.HasValue && request.RepeatDays.HasValue || request.ReminderOn.HasValue && (request.ReminderOn.Value < today.AddDays(-1) || request.ReminderOn.Value > today.AddDays(366)), AppErrorCodes.Validation);

            await wishlists.SetReminderAsync(unitOfWork, userId, wishlistId, request.ReminderOn, request.RepeatDays, null, false);

            var wishlist = await GetByIdAsync(unitOfWork, userId, wishlistId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(wishlist);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Wishlist> CompleteReminderAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistReminderInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            var list = await GetByIdAsync(unitOfWork, userId, wishlistId);
            Guard.ThrowIfNot<ValidationAppException>(request.ReminderOn.HasValue, AppErrorCodes.Validation);

            if (list.ReminderOn != request.ReminderOn)
            {
                return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(list);
            }

            var today = DateOnly.FromDateTime(Clock.GetUtcNow().UtcDateTime);
            var basis = list.ReminderOn!.Value > today ? list.ReminderOn.Value : today;
            var next = list.RepeatDays.HasValue ? basis.AddDays(list.RepeatDays.Value) : (DateOnly?)null;

            await wishlists.SetReminderAsync(unitOfWork, userId, wishlistId, next, list.RepeatDays, request.ReminderOn, true);

            var wishlist = await GetByIdAsync(unitOfWork, userId, wishlistId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(wishlist);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Shopping.Wishlist>> GetAllAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.Wishlist>, IReadOnlyList<DTOs.Shopping.Wishlist>>(await wishlists.GetAllAsync(unitOfWork, userId));
    }

    public async Task<DTOs.Shopping.Wishlist> CreateAsync(Guid userId, DTOs.Shopping.WishlistInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            var name = request.Name.Trim();
            Guard.ThrowIf<ConflictAppException>(await wishlists.GetByNameAsync(unitOfWork, userId, name) is not null, AppErrorCodes.WishlistNameExists);

            var wishlistId = unitOfWork.GeneratePrimaryKey();

            await wishlists.CreateAsync(unitOfWork, wishlistId, userId, name);

            var wishlist = await GetByIdAsync(unitOfWork, userId, wishlistId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(wishlist);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Wishlist> GetByIdAsync(Guid userId, Guid wishlistId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(await GetByIdAsync(unitOfWork, userId, wishlistId));
    }

    public async Task<DTOs.Shopping.Wishlist> UpdateAsync(Guid userId, Guid wishlistId, DTOs.Shopping.WishlistInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            var name = request.Name.Trim();
            var existing = await wishlists.GetByNameAsync(unitOfWork, userId, name);
            Guard.ThrowIf<ConflictAppException>(existing is not null && existing.Id != wishlistId, AppErrorCodes.WishlistNameExists);

            await wishlists.UpdateAsync(unitOfWork, userId, wishlistId, name);

            var wishlist = await GetByIdAsync(unitOfWork, userId, wishlistId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Wishlist, DTOs.Shopping.Wishlist>(wishlist);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid userId, Guid wishlistId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            Guard.ThrowIfNot<NotFoundAppException>(await wishlists.SoftDeleteAsync(unitOfWork, userId, wishlistId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Shopping.WishlistItem>> GetItemsAsync(Guid userId, Guid wishlistId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

        return Mapper.Map<IReadOnlyList<Entities.Shopping.WishlistItem>, IReadOnlyList<DTOs.Shopping.WishlistItem>>(await wishlists.GetItemsAsync(unitOfWork, wishlistId));
    }

    public async Task AddItemAsync(Guid userId, Guid wishlistId, Guid productId)
    {
        _ = Guard.Found(await products.GetByIdAsync(productId));

        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            var itemId = await wishlists.GetItemIdAsync(unitOfWork, wishlistId, productId);
            if (itemId.HasValue)
            {
                await wishlists.RestoreItemAsync(unitOfWork, wishlistId, productId, userId);
            }
            else
            {
                await wishlists.CreateItemAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), wishlistId, productId, userId);
            }

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task RemoveItemAsync(Guid userId, Guid wishlistId, Guid productId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            Guard.ThrowIfNot<NotFoundAppException>(await wishlists.SoftDeleteItemAsync(unitOfWork, wishlistId, productId, userId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task UpdateItemQuantityAsync(Guid userId, Guid wishlistId, Guid productId, DTOs.Shopping.WishlistItemInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

            Guard.ThrowIfNot<NotFoundAppException>(await wishlists.UpdateItemQuantityAsync(unitOfWork, wishlistId, productId, request.Quantity, userId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Reads one of the user's wishlists or raises not found.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">Owner of the wishlist.</param>
    /// <param name="wishlistId">Wishlist to read.</param>
    /// <returns>The wishlist.</returns>
    private async Task<Entities.Shopping.Wishlist> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId)
    {
        return Guard.Found(await wishlists.GetByIdAsync(unitOfWork, userId, wishlistId));
    }

    public async Task<PageResult<DTOs.Shopping.Wishlist>> GetPageAsync(Guid userId, SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.Wishlists);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await wishlists.GetPageAsync(unitOfWork, userId, page);

        return rows.Map(row => Mapper.Map<DTOs.Shopping.Wishlist>(row));
    }

    public async Task<PageResult<DTOs.Shopping.WishlistItem>> GetItemsPageAsync(Guid userId, Guid wishlistId, SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.WishlistItems);

        await using var unitOfWork = await InitialiseUnitOfWork();

        _ = await GetByIdAsync(unitOfWork, userId, wishlistId);

        var rows = await wishlists.GetItemsPageAsync(unitOfWork, wishlistId, page);

        return rows.Map(row => Mapper.Map<DTOs.Shopping.WishlistItem>(row));
    }
}
