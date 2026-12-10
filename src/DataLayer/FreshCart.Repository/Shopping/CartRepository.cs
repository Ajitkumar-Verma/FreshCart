using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;
public sealed class CartRepository(IUnitOfWork unitOfWork) : ICartRepository
{
    public async Task<Entities.Shopping.Cart?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartGetByUser, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.Cart>(command);
        }, cancellationToken);
    }

    public async Task CreateAsync(Guid cartId, Guid userId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartCreate, parameters: new { CartId = cartId, UserId = userId, CreatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Shopping.CartItem>> GetItemsAsync(Guid cartId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartItemGetAll, parameters: new { CartId = cartId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Shopping.CartItem>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Shopping.CartItem?> GetItemByVariantAsync(Guid cartId, Guid productVariantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartItemGetByVariant, parameters: new { CartId = cartId, ProductVariantId = productVariantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Shopping.CartItem>(command);
        }, cancellationToken);
    }

    public async Task CreateItemAsync(Guid itemId, Guid cartId, Guid productVariantId, decimal quantity, Guid userId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartItemCreate, parameters: new { ItemId = itemId, CartId = cartId, ProductVariantId = productVariantId, Quantity = quantity, CreatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateItemAsync(Guid itemId, decimal quantity, Guid userId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartItemUpdate, parameters: new { ItemId = itemId, Quantity = quantity, UpdatedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteItemAsync(Guid cartId, Guid productVariantId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ShoppingCartItemSoftDelete, parameters: new { CartId = cartId, ProductVariantId = productVariantId, DeletedBy = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
