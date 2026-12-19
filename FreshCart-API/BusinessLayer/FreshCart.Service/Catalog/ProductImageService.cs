using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Catalog;
using FreshCart.Service.Common;

namespace FreshCart.Service.Catalog;
public sealed class ProductImageService(
    ICoreServices coreServices,
    IProductImageRepository images,
    IProductRepository products,
    IShopRepository shops,
    IProductImageStorage storage) : ServiceBase(coreServices), IProductImageService
{
    public async Task<IReadOnlyList<DTOs.Catalog.ProductImage>> GetByProductAsync(Guid productId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIf<NotFoundAppException>(await products.GetByIdAsync(unitOfWork, productId) is null, AppErrorCodes.NotFound);

        var result = await images.GetByProductAsync(unitOfWork, productId);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.ProductImage>>(result);
    }

    public async Task<DTOs.Catalog.ProductImage> CreateAsync(Guid productId, DTOs.Catalog.ProductImageInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);
            Validate(request);

            var image = BuildProductImage(request, unitOfWork.GeneratePrimaryKey(), productId);

            var result = await CreateProductImageAndReadAsync(unitOfWork, image, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.ProductImage>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.ProductImage> UploadAsync(Guid productId, DTOs.Catalog.ProductImageUpload request, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(request.Content.Length == 0 || request.Content.Length > FileTransferPolicy.MaximumBytes, AppErrorCodes.Validation);

        await using (var unitOfWork = await InitialiseUnitOfWork())
        {
            await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);
        }

        await using var content = new MemoryStream(request.Content, writable: false);
        var stored = await storage.StoreAsync(content, request.FileName, request.ContentType);
        try
        {
            return await CreateAsync(productId, new DTOs.Catalog.ProductImageInput { ImageUrl = stored.Url, AltText = request.AltText, SortOrder = request.SortOrder }, actorUserId);
        }
        catch
        {
            await storage.DeleteAsync(stored.Url);
            throw;
        }
    }

    public async Task<DTOs.Catalog.ProductImage> UpdateAsync(Guid productId, Guid imageId, DTOs.Catalog.ProductImageInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);
            Validate(request);

            var result = Guard.Found(await UpdateProductImageAndReadAsync(unitOfWork, BuildProductImage(request, imageId, productId), actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.ProductImage>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid productId, Guid imageId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await images.SoftDeleteAsync(unitOfWork, productId, imageId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the product exists and the actor can manage its shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="productId">The product being changed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureProductAccessAsync(IUnitOfWork unitOfWork, Guid productId, Guid actorUserId)
    {
        var shopId = await products.GetShopIdAsync(unitOfWork, productId);
        Guard.ThrowIf<NotFoundAppException>(shopId is null, AppErrorCodes.NotFound);

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId!.Value, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Checks the image request rules.</summary>
    /// <param name="request">The image request.</param>
    private static void Validate(DTOs.Catalog.ProductImageInput request)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.ImageUrl) || request.SortOrder < 0, AppErrorCodes.Validation);
    }

    /// <summary>Maps an image request to an entity.</summary>
    /// <param name="request">The image request.</param>
    /// <param name="id">The image identifier.</param>
    /// <param name="productId">The owning product.</param>
    /// <returns>The image entity.</returns>
    private Entities.Catalog.ProductImage BuildProductImage(DTOs.Catalog.ProductImageInput request, Guid id, Guid productId)
    {
        var entity = Mapper.Map<DTOs.Catalog.ProductImageInput, Entities.Catalog.ProductImage>(request);
        entity.Id = id;
        entity.ProductId = productId;

        return entity;
    }

    /// <summary>Creates an image and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="image">The image to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created image.</returns>
    private async Task<Entities.Catalog.ProductImage> CreateProductImageAndReadAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId)
    {
        var changed = await images.CreateAsync(unitOfWork, image, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await images.GetByIdAsync(unitOfWork, image.ProductId, image.Id));
    }

    /// <summary>Updates an image and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="image">The image values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated image, or null when nothing changed.</returns>
    private async Task<Entities.Catalog.ProductImage?> UpdateProductImageAndReadAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductImage image, Guid actorUserId)
    {
        Guard.Found(await images.GetByIdAsync(unitOfWork, image.ProductId, image.Id));

        var changed = await images.UpdateAsync(unitOfWork, image, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await images.GetByIdAsync(unitOfWork, image.ProductId, image.Id));
    }
}
