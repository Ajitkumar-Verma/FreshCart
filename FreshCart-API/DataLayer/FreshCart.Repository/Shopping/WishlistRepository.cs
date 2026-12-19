using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Shopping;

public class WishlistRepository : IWishlistRepository
{
    public async Task SetReminderAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId, DateOnly? reminderOn, int? repeatDays, DateOnly? expectedReminderOn, bool requireExpected)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingWishlistSetReminder,
            new
            {
                UserId = userId,
                WishlistId = wishlistId,
                ReminderOn = reminderOn?.ToDateTime(TimeOnly.MinValue),
                RepeatDays = repeatDays,
                ExpectedReminderOn = expectedReminderOn?.ToDateTime(TimeOnly.MinValue),
                RequireExpected = requireExpected
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.Wishlist>(
            StoredProcedures.ShoppingWishlistGetAll,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.Wishlist?> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Wishlist>(
            StoredProcedures.ShoppingWishlistGetById,
            new
            {
                UserId = userId,
                WishlistId = wishlistId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Shopping.Wishlist?> GetByNameAsync(IUnitOfWork unitOfWork, Guid userId, string name)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Wishlist>(
            StoredProcedures.ShoppingWishlistGetByName,
            new
            {
                UserId = userId,
                Name = name
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid userId, string name)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingWishlistCreate,
            new
            {
                WishlistId = wishlistId,
                UserId = userId,
                Name = name,
                CreatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId, string name)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingWishlistUpdate,
            new
            {
                UserId = userId,
                WishlistId = wishlistId,
                Name = name,
                UpdatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid wishlistId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingWishlistSoftDelete,
            new
            {
                UserId = userId,
                WishlistId = wishlistId,
                DeletedBy = userId
            });
    }

    public async Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(IUnitOfWork unitOfWork, Guid wishlistId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.WishlistItem>(
            StoredProcedures.ShoppingWishlistItemGetAll,
            new
            {
                WishlistId = wishlistId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Guid?> GetItemIdAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Guid?>(
            StoredProcedures.ShoppingWishlistItemGetId,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateItemAsync(IUnitOfWork unitOfWork, Guid itemId, Guid wishlistId, Guid productId, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingWishlistItemCreate,
            new
            {
                ItemId = itemId,
                WishlistId = wishlistId,
                ProductId = productId,
                CreatedBy = userId,
                Quantity = 1m
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task RestoreItemAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingWishlistItemRestore,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                UpdatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> UpdateItemQuantityAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, decimal quantity, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingWishlistItemUpdateQuantity,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                Quantity = quantity,
                UpdatedBy = userId
            });
    }

    public async Task<bool> SoftDeleteItemAsync(IUnitOfWork unitOfWork, Guid wishlistId, Guid productId, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingWishlistItemSoftDelete,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                DeletedBy = userId
            });
    }

    public Task<PageResult<Entities.Shopping.WishlistPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Shopping.WishlistPageRecord>(unitOfWork, StoredProcedures.ShoppingWishlistGetPage, page, new { UserId = userId });
    }

    public Task<PageResult<Entities.Shopping.WishlistItemPageRecord>> GetItemsPageAsync(IUnitOfWork unitOfWork, Guid wishlistId, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Shopping.WishlistItemPageRecord>(unitOfWork, StoredProcedures.ShoppingWishlistItemGetPage, page, new { WishlistId = wishlistId });
    }
}
