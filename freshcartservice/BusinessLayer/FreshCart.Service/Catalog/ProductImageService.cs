using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Catalog;

namespace FreshCart.Service.Catalog;
public sealed class ProductImageService(
    IProductImageRepository images,
    IProductRepository products,
    IShopRepository shops,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IProductImageService
{
    public async Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (await products.GetByIdAsync(productId, cancellationToken)is null)
            throw new NotFoundAppException();

        return await images.GetByProductAsync(productId, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage> CreateAsync(Guid productId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        Validate(request);
        var image = BuildProductImage(request, UnitOfWork.GeneratePrimaryKey(), productId);

        return await CreateProductImageAndReadAsync(image, actorUserId, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage> UpdateAsync(Guid productId, Guid imageId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        Validate(request);

        return await UpdateProductImageAndReadAsync(BuildProductImage(request, imageId, productId), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        if (!await images.SoftDeleteAsync(productId, imageId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureProductAccessAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static void Validate(DTOs.Catalog.ProductImageInput request)
    {
        if (string.IsNullOrWhiteSpace(request.ImageUrl) || request.SortOrder < 0)
            throw new ValidationAppException();
    }

    private Entities.Catalog.ProductImage BuildProductImage(DTOs.Catalog.ProductImageInput request, Guid id, Guid productId)
    {
        var entity = mapper.Map<DTOs.Catalog.ProductImageInput, Entities.Catalog.ProductImage>(request);
        entity.Id = id;
        entity.ProductId = productId;

        return entity;
    }

    private async Task<Entities.Catalog.ProductImage> CreateProductImageAndReadAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await images.CreateAsync(image, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Catalog.ProductImage result = Guard.Found(await images.GetByIdAsync(image.ProductId, image.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Catalog.ProductImage?> UpdateProductImageAndReadAsync(Entities.Catalog.ProductImage image, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await images.GetByIdAsync(image.ProductId, image.Id, cancellationToken));

            var changed = await images.UpdateAsync(image, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Catalog.ProductImage? result = Guard.Found(await images.GetByIdAsync(image.ProductId, image.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
