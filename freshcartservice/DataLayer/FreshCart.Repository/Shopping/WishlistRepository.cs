using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;
public sealed class WishlistRepository(IUnitOfWork unitOfWork) : IWishlistRepository
{
    public async Task SetReminderAsync(Guid userId, Guid wishlistId, DateOnly? reminderOn, int? repeatDays, DateOnly? expectedReminderOn, bool requireExpected, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistSetReminder,
            parameters: new
            {
                UserId = userId,
                WishlistId = wishlistId,
                ReminderOn = reminderOn?.ToDateTime(TimeOnly.MinValue),
                RepeatDays = repeatDays,
                ExpectedReminderOn = expectedReminderOn?.ToDateTime(TimeOnly.MinValue),
                RequireExpected = requireExpected
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<IReadOnlyList<Entities.Shopping.Wishlist>> GetAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistGetAll,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Shopping.Wishlist>(command)).AsList();
    }

    public async Task<Entities.Shopping.Wishlist?> GetByIdAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistGetById,
            parameters: new
            {
                UserId = userId,
                WishlistId = wishlistId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.Wishlist>(command);
    }

    public async Task<Entities.Shopping.Wishlist?> GetByNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistGetByName,
            parameters: new
            {
                UserId = userId,
                Name = name
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.Wishlist>(command);
    }

    public async Task CreateAsync(Guid wishlistId, Guid userId, string name, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistCreate,
            parameters: new
            {
                WishlistId = wishlistId,
                UserId = userId,
                Name = name,
                CreatedBy = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(Guid userId, Guid wishlistId, string name, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistUpdate,
            parameters: new
            {
                UserId = userId,
                WishlistId = wishlistId,
                Name = name,
                UpdatedBy = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<bool> SoftDeleteAsync(Guid userId, Guid wishlistId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShoppingWishlistSoftDelete,
            new
            {
                UserId = userId,
                WishlistId = wishlistId,
                DeletedBy = userId
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Shopping.WishlistItem>> GetItemsAsync(Guid wishlistId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistItemGetAll,
            parameters: new
            {
                WishlistId = wishlistId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Shopping.WishlistItem>(command)).AsList();
    }

    public async Task<Guid?> GetItemIdAsync(Guid wishlistId, Guid productId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistItemGetId,
            parameters: new
            {
                WishlistId = wishlistId,
                ProductId = productId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Guid?>(command);
    }

    public async Task CreateItemAsync(Guid itemId, Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistItemCreate,
            parameters: new
            {
                ItemId = itemId,
                WishlistId = wishlistId,
                ProductId = productId,
                CreatedBy = userId,
                Quantity = 1m
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task RestoreItemAsync(Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ShoppingWishlistItemRestore,
            parameters: new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                UpdatedBy = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }

    public async Task<bool> UpdateItemQuantityAsync(Guid wishlistId, Guid productId, decimal quantity, Guid userId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShoppingWishlistItemUpdateQuantity,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                Quantity = quantity,
                UpdatedBy = userId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteItemAsync(Guid wishlistId, Guid productId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.ShoppingWishlistItemSoftDelete,
            new
            {
                WishlistId = wishlistId,
                ProductId = productId,
                DeletedBy = userId
            },
            cancellationToken
        );
    }
}
