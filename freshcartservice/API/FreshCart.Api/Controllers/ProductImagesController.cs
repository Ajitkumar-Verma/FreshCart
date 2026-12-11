using AutoMapper;
using DeleteDTOs = FreshCart.Common.Requests.Delete;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using PostDTOs = FreshCart.Common.Requests.Post;
using PutDTOs = FreshCart.Common.Requests.Put;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Manages image URL metadata for products.</summary>
/// <param name="images">Images.</param>
/// <param name="storage">Storage.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.ProductImages)]
public sealed class ProductImagesController(IProductImageService images, IProductImageStorage storage, IErrorLocalizer localizer, ILogger<ProductImagesController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists visible image metadata for a public product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns product images.</response>
    /// <response code="404">Product not found.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.ProductImageResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByProduct(Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await images.GetByProductAsync(productId, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Catalog.ProductImage>, IReadOnlyList<DTOs.Catalog.ProductImage>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.ProductImage>, IReadOnlyList<ResponseDTOs.Get.Catalog.ProductImageResponse>>(details);

            return CreateSuccessResponse(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Adds image URL metadata to a managed product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="request">Image URL, alt text, and display order.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Image metadata created.</response>
    /// <response code="400">Image metadata invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Product access denied.</response>
    /// <response code="404">Product not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPost]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductImageResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(Guid productId, [FromBody] PostDTOs.Catalog.CreateProductImageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Catalog.CreateProductImageRequest, DTOs.Catalog.ProductImageInput>(request);

            var created = await images.CreateAsync(productId, requestDto, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.ProductImage, ResponseDTOs.Get.Catalog.ProductImageResponse>(mapper.Map<Entities.Catalog.ProductImage, DTOs.Catalog.ProductImage>(created)), StatusCodes.Status201Created));
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Uploads an image file to local storage and attaches it to a managed product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="file">PNG, JPEG, GIF, or WebP image file, up to 5 MiB.</param>
    /// <param name="altText">Optional accessible image description.</param>
    /// <param name="sortOrder">Non-negative position within the product gallery.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Image uploaded and attached.</response>
    /// <response code="400">Unsupported image or invalid upload details.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Product access denied.</response>
    /// <response code="404">Product not found.</response>
    /// <response code="500">Image upload failed.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.ProductImageUpload)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024 + 64 * 1024)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductImageResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Upload(Guid productId, IFormFile file, [FromForm] string? altText, [FromForm] int sortOrder, CancellationToken cancellationToken)
    {
        if (file is null || file.Length <= 0 || file.Length > 5 * 1024 * 1024 || sortOrder < 0 || altText?.Length > 250)
            return CreateErrorResponse(new ValidationAppException());
        DTOs.Catalog.StoredProductImage? stored = null;
        try
        {
            await using var stream = file.OpenReadStream();
            stored = await storage.StoreAsync(stream, file.FileName, file.ContentType, cancellationToken);
            var image = await images.CreateAsync(productId, new DTOs.Catalog.ProductImageInput { ImageUrl = stored.Url, AltText = altText, SortOrder = sortOrder }, GetActorId(), cancellationToken);

            return StatusCode(StatusCodes.Status201Created, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.ProductImage, ResponseDTOs.Get.Catalog.ProductImageResponse>(mapper.Map<Entities.Catalog.ProductImage, DTOs.Catalog.ProductImage>(image)), StatusCodes.Status201Created));
        }
        catch (OperationCanceledException)
        {
            if (stored is not null)
                await storage.DeleteAsync(stored.Url, CancellationToken.None);
            throw;
        }
        catch (AppException exception)
        {
            if (stored is not null)
                await storage.DeleteAsync(stored.Url, CancellationToken.None);

            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            if (stored is not null)
                await storage.DeleteAsync(stored.Url, CancellationToken.None);

            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Updates image URL metadata for a managed product.</summary>
    /// <param name="productId">Product GUID.</param>
    /// <param name="imageId">Image GUID.</param>
    /// <param name="request">Updated image URL and display details.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Image updated.</response>
    /// <response code="400">Image metadata invalid.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Product access denied.</response>
    /// <response code="404">Product image not found.</response>
    /// <returns>The operation result.</returns>
    [HttpPut(ApiRoutes.ProductImageById)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductImageResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid productId, Guid imageId, [FromBody] PutDTOs.Catalog.UpdateProductImageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Catalog.UpdateProductImageRequest, DTOs.Catalog.ProductImageInput>(request);

            var serviceResult = await images.UpdateAsync(productId, imageId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Catalog.ProductImage, DTOs.Catalog.ProductImage>(serviceResult);
            var response = mapper.Map<DTOs.Catalog.ProductImage, ResponseDTOs.Get.Catalog.ProductImageResponse>(details);

            return CreateSuccessResponse(response);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    /// <summary>Soft-deletes product image URL metadata.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Image deleted.</response>
    /// <response code="401">Authentication required.</response>
    /// <response code="403">Product access denied.</response>
    /// <response code="404">Product image not found.</response>
    /// <returns>The operation result.</returns>
    [HttpDelete(ApiRoutes.ProductImageById)]
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Catalog.DeleteProductImageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Catalog.DeleteProductImageRequest, DTOs.Catalog.DeleteProductImageInput>(request);

            await images.DeleteAsync(routeInput.ProductId, routeInput.ImageId, GetActorId(), cancellationToken);

            return CreateSuccessResponse(true);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (AppException exception)
        {
            return CreateErrorResponse(exception);
        }
        catch (Exception exception)
        {
            return CreateInternalErrorResponse(exception);
        }
    }

    private Guid GetActorId()
    {
        var subject = User.FindFirstValue(TokenClaimNames.Subject);

        return Guid.TryParse(subject, out var actorId) ? actorId : throw new UnauthorizedAppException();
    }
}
