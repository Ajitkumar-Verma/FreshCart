using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Catalog;

namespace FreshCart.Service.Catalog;
public sealed class ProductImageService(IProductImageRepository images, IProductRepository products, IShopRepository shops, IUnitOfWork unitOfWork, IMapper mapper) : IProductImageService
{
    public async Task<IReadOnlyList<Entities.Catalog.ProductImage>> GetByProductAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        if (await products.GetByIdAsync(productId, cancellationToken)is null)
            throw new NotFoundAppException();

        return await images.GetByProductAsync(productId, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage> CreateAsync(Guid productId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        Validate(request);
        var image = BuildProductImage(request, unitOfWork.CreatePrimaryKey(), productId);

        return await images.CreateAsync(image, actorUserId, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductImage> UpdateAsync(Guid productId, Guid imageId, DTOs.Catalog.ProductImageInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        Validate(request);

        return await images.UpdateAsync(BuildProductImage(request, imageId, productId), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid productId, Guid imageId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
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
}
