using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IService.Orders;
using FreshCart.Service.Common;

namespace FreshCart.Service.Orders;

public sealed class DirectPurchaseService(ICoreServices coreServices, IProductRepository products) : ServiceBase(coreServices), IDirectPurchaseService
{
    public async Task<DTOs.Shopping.CartItem> GetItemAsync(DTOs.Orders.DirectPurchaseInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetItemAsync(unitOfWork, request);
    }

    public async Task<DTOs.Shopping.CartItem> GetItemAsync(IUnitOfWork unitOfWork, DTOs.Orders.DirectPurchaseInput request)
    {
        Guard.NotNull(request, nameof(request));
        Guard.NotEmpty(request.ProductVariantId, nameof(request.ProductVariantId));
        Guard.ThrowIf<ValidationAppException>(request.Quantity < PurchaseLimits.MinimumQuantity || request.Quantity > PurchaseLimits.MaximumQuantity, AppErrorCodes.Validation);

        var variant = Guard.Found(await products.GetVariantByIdAsync(unitOfWork, request.ProductVariantId));
        Guard.ThrowIfNot<NotFoundAppException>(variant.IsActive, AppErrorCodes.NotFound);

        var product = Guard.Found(await products.GetByIdAsync(unitOfWork, variant.ProductId));

        var item = new Entities.Shopping.CartItem
        {
            Id = variant.Id,
            ProductVariantId = variant.Id,
            ShopId = product.ShopId,
            ProductId = variant.ProductId,
            ImageUrl = product.ImageUrl,
            Origin = product.Origin,
            Season = product.Season,
            Grade = product.Grade,
            PackedOn = product.PackedOn,
            StorageInstructions = product.StorageInstructions,
            CertificationName = product.CertificationName,
            CertificationReference = product.CertificationReference,
            ProductName = product.Name,
            SKU = variant.SKU,
            UnitName = variant.UnitName,
            UnitQuantity = variant.UnitQuantity,
            UnitPrice = variant.UnitPrice,
            CurrencyCode = variant.CurrencyCode,
            Quantity = request.Quantity,
            LineTotal = decimal.Round(variant.UnitPrice * request.Quantity, 2, MidpointRounding.AwayFromZero),
            IsAvailable = true
        };

        return Mapper.Map<DTOs.Shopping.CartItem>(item);
    }
}
