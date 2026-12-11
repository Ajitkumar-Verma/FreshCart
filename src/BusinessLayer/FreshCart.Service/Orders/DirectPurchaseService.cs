using Microsoft.Extensions.Configuration;
using FreshCart.Common.Persistence;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IService.Orders;

namespace FreshCart.Service.Orders;
public sealed class DirectPurchaseService(
    IProductRepository products,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IDirectPurchaseService
{
    public async Task<Entities.Shopping.CartItem> GetItemAsync(DTOs.Orders.DirectPurchaseInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        Guard.NotNull(request, nameof(request));
        Guard.NotEmpty(request.ProductVariantId, nameof(request.ProductVariantId));
        if (request.Quantity < PurchaseLimits.MinimumQuantity || request.Quantity > PurchaseLimits.MaximumQuantity)
            throw new ValidationAppException();
        var variant = await products.GetVariantByIdAsync(request.ProductVariantId, cancellationToken) ?? throw new NotFoundAppException();
        if (!variant.IsActive)
            throw new NotFoundAppException();
        var product = await products.GetByIdAsync(variant.ProductId, cancellationToken) ?? throw new NotFoundAppException();

        return new Entities.Shopping.CartItem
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
    }
}
