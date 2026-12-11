using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Catalog;
using FreshCart.IService.Shopping;
using System.Data;

namespace FreshCart.Service.Shopping;
public sealed class CartService(
    ICartRepository carts,
    IProductService products,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ICartService
{
    public async Task<Entities.Shopping.Cart> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        Entities.Shopping.Cart cart;
        try
        {
            cart = await GetOrCreateAsync(userId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        return await LoadAsync(cart, cancellationToken);
    }

    public async Task<Entities.Shopping.Cart> AddItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        _ = await products.GetVariantForStoreAsync(productVariantId, cancellationToken);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        Entities.Shopping.Cart cart;
        try
        {
            cart = await GetOrCreateAsync(userId, cancellationToken);
            var item = await carts.GetItemByVariantAsync(cart.Id, productVariantId, cancellationToken);
            if (item is null)
                await carts.CreateItemAsync(UnitOfWork.GeneratePrimaryKey(), cart.Id, productVariantId, request.Quantity, userId, cancellationToken);
            else
                await carts.UpdateItemAsync(item.Id, item.IsDeleted ? request.Quantity : item.Quantity + request.Quantity, userId, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }

        return await LoadAsync(cart, cancellationToken);
    }

    public async Task<Entities.Shopping.Cart> UpdateItemAsync(Guid userId, Guid productVariantId, DTOs.Shopping.CartItemInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var cart = await carts.GetByUserIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();

        var item = await carts.GetItemByVariantAsync(cart.Id, productVariantId, cancellationToken);
        if (item is null || item.IsDeleted)
            throw new NotFoundAppException();
        await carts.UpdateItemAsync(item.Id, request.Quantity, userId, cancellationToken);

        return await LoadAsync(cart, cancellationToken);
    }

    public async Task<Entities.Shopping.Cart> RemoveItemAsync(Guid userId, Guid productVariantId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var cart = await carts.GetByUserIdAsync(userId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await carts.SoftDeleteItemAsync(cart.Id, productVariantId, userId, cancellationToken))
            throw new NotFoundAppException();

        return await LoadAsync(cart, cancellationToken);
    }

    private async Task<Entities.Shopping.Cart> GetOrCreateAsync(Guid userId, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByUserIdAsync(userId, cancellationToken);
        if (cart is not null)
            return cart;
        cart = new Entities.Shopping.Cart
        {
            Id = UnitOfWork.GeneratePrimaryKey(),
            UserId = userId
        };
        await carts.CreateAsync(cart.Id, userId, cancellationToken);

        return cart;
    }

    private async Task<Entities.Shopping.Cart> LoadAsync(Entities.Shopping.Cart cart, CancellationToken cancellationToken)
    {
        var items = await carts.GetItemsAsync(cart.Id, cancellationToken);
        cart.Items = items;
        cart.Subtotal = items.Sum(item => item.LineTotal);

        return cart;
    }
}
