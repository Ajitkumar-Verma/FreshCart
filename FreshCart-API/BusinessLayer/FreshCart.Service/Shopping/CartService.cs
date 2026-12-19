using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Catalog;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;

public sealed class CartService(ICoreServices coreServices, ICartRepository carts, IProductService products) : ServiceBase(coreServices), ICartService
{
    public async Task<DTOs.Shopping.Cart> GetAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var cart = await GetOrCreateAsync(unitOfWork, userId);
            var loaded = await LoadAsync(unitOfWork, cart);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(loaded);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Cart> AddItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request)
    {
        _ = await products.GetVariantForStoreAsync(productVariantId);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var cart = await GetOrCreateAsync(unitOfWork, userId);
            var item = await carts.GetItemByVariantAsync(unitOfWork, cart.Id, productVariantId);
            if (item is null)
            {
                await carts.CreateItemAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), cart.Id, productVariantId, request.Quantity, userId);
            }
            else
            {
                await carts.UpdateItemAsync(unitOfWork, item.Id, item.IsDeleted ? request.Quantity : item.Quantity + request.Quantity, userId);
            }

            var loaded = await LoadAsync(unitOfWork, cart);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(loaded);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Cart> UpdateItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            var cart = Guard.Found(await carts.GetByUserIdAsync(unitOfWork, userId));
            var item = await carts.GetItemByVariantAsync(unitOfWork, cart.Id, productVariantId);
            Guard.ThrowIf<NotFoundAppException>(item is null || item.IsDeleted, AppErrorCodes.NotFound);

            await carts.UpdateItemAsync(unitOfWork, item!.Id, request.Quantity, userId);

            var loaded = await LoadAsync(unitOfWork, cart);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(loaded);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Cart> RemoveItemAsync(Guid userId, Guid productVariantId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            var cart = Guard.Found(await carts.GetByUserIdAsync(unitOfWork, userId));
            Guard.ThrowIfNot<NotFoundAppException>(await carts.SoftDeleteItemAsync(unitOfWork, cart.Id, productVariantId, userId), AppErrorCodes.NotFound);

            var loaded = await LoadAsync(unitOfWork, cart);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Cart, DTOs.Shopping.Cart>(loaded);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Returns the user's cart, creating an empty one when none exists.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">Owner of the cart.</param>
    /// <returns>The existing or newly created cart.</returns>
    private async Task<Entities.Shopping.Cart> GetOrCreateAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        var cart = await carts.GetByUserIdAsync(unitOfWork, userId);
        if (cart is not null)
        {
            return cart;
        }

        cart = new Entities.Shopping.Cart
        {
            Id = unitOfWork.GeneratePrimaryKey(),
            UserId = userId
        };

        await carts.CreateAsync(unitOfWork, cart.Id, userId);

        return cart;
    }

    /// <summary>Loads the cart's items and computes its subtotal.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="cart">Cart to populate.</param>
    /// <returns>The populated cart.</returns>
    private async Task<Entities.Shopping.Cart> LoadAsync(IUnitOfWork unitOfWork, Entities.Shopping.Cart cart)
    {
        var items = await carts.GetItemsAsync(unitOfWork, cart.Id);
        cart.Items = items;
        cart.Subtotal = items.Sum(item => item.LineTotal);

        return cart;
    }
}
