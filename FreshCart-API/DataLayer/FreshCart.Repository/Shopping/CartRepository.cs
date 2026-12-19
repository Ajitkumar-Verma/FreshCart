using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using System.Data;

namespace FreshCart.Repository.Shopping;

public class CartRepository : ICartRepository
{
    public async Task<Entities.Shopping.Cart?> GetByUserIdAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.Cart>(
            StoredProcedures.ShoppingCartGetByUser,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid cartId, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingCartCreate,
            new
            {
                CartId = cartId,
                UserId = userId,
                CreatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Shopping.CartItem>> GetItemsAsync(IUnitOfWork unitOfWork, Guid cartId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.CartItem>(
            StoredProcedures.ShoppingCartItemGetAll,
            new
            {
                CartId = cartId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.CartItem?> GetItemByVariantAsync(IUnitOfWork unitOfWork, Guid cartId, Guid productVariantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.CartItem>(
            StoredProcedures.ShoppingCartItemGetByVariant,
            new
            {
                CartId = cartId,
                ProductVariantId = productVariantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateItemAsync(IUnitOfWork unitOfWork, Guid itemId, Guid cartId, Guid productVariantId, decimal quantity, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingCartItemCreate,
            new
            {
                ItemId = itemId,
                CartId = cartId,
                ProductVariantId = productVariantId,
                Quantity = quantity,
                CreatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateItemAsync(IUnitOfWork unitOfWork, Guid itemId, decimal quantity, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingCartItemUpdate,
            new
            {
                ItemId = itemId,
                Quantity = quantity,
                UpdatedBy = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SoftDeleteItemAsync(IUnitOfWork unitOfWork, Guid cartId, Guid productVariantId, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.ShoppingCartItemSoftDelete,
            new
            {
                CartId = cartId,
                ProductVariantId = productVariantId,
                DeletedBy = userId
            });
    }
}
