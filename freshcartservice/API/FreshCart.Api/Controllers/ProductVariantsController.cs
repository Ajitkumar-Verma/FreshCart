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
/// <summary>Lists and manages the sellable size and price variants of products.</summary>
/// <param name="products">Products.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.ProductVariants)]
public sealed class ProductVariantsController(IProductService products, IErrorLocalizer localizer, ILogger<ProductVariantsController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists active variants for an approved product.</summary>
    /// <param name="productId">GUID of the product.</param>
    /// <param name="cancellationToken">Cancels the variant query.</param>
    /// <response code="200">Returns active sale variants.</response>
    /// <response code="404">The product is not available.</response>
    /// <response code="500">The server could not retrieve variants.</response>
    /// <returns>The operation result.</returns>
    [AllowAnonymous]
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Catalog.ProductVariantResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll([FromRoute] Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await products.GetVariantsAsync(productId, cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Catalog.ProductVariant>, IReadOnlyList<DTOs.Catalog.ProductVariant>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Catalog.ProductVariant>, IReadOnlyList<ResponseDTOs.Get.Catalog.ProductVariantResponse>>(details);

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

    /// <summary>Adds a size and price option to a product.</summary>
    /// <param name="productId">GUID of the product that receives the variant.</param>
    /// <param name="request">SKU, sale unit, quantity, price, currency, and default selection.</param>
    /// <param name="cancellationToken">Cancels variant creation.</param>
    /// <response code="201">The variant was created.</response>
    /// <response code="400">The variant fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage this product's shop.</response>
    /// <response code="404">The product does not exist.</response>
    /// <response code="500">The server could not create the variant.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductVariantResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromRoute] Guid productId, [FromBody] PostDTOs.Catalog.CreateProductVariantRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Catalog.CreateProductVariantRequest, DTOs.Catalog.ProductVariantInput>(request);

            var created = await products.CreateVariantAsync(productId, requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { productId, variantId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.ProductVariant, ResponseDTOs.Get.Catalog.ProductVariantResponse>(mapper.Map<Entities.Catalog.ProductVariant, DTOs.Catalog.ProductVariant>(created)), StatusCodes.Status201Created));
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

    /// <summary>Gets a variant from the manager view for its parent product.</summary>
    /// <param name="productId">GUID of the parent product.</param>
    /// <param name="variantId">GUID of the variant.</param>
    /// <param name="cancellationToken">Cancels the variant query.</param>
    /// <response code="200">Returns the requested variant.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The product variant does not exist.</response>
    /// <response code="500">The server could not retrieve the variant.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.ProductVariantById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductVariantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid productId, [FromRoute] Guid variantId, CancellationToken cancellationToken)
    {
        try
        {
            var variant = await products.GetVariantForManagementAsync(variantId, GetActorId(), cancellationToken);
            if (variant.ProductId != productId)
                throw new NotFoundAppException();

            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.ProductVariant, ResponseDTOs.Get.Catalog.ProductVariantResponse>(mapper.Map<Entities.Catalog.ProductVariant, DTOs.Catalog.ProductVariant>(variant)));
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

    /// <summary>Updates a product variant and records any price change.</summary>
    /// <param name="productId">GUID of the parent product.</param>
    /// <param name="variantId">GUID of the variant to update.</param>
    /// <param name="request">Updated SKU, sale unit, quantity, price, currency, and active state.</param>
    /// <param name="cancellationToken">Cancels the update request.</param>
    /// <response code="200">The variant was updated.</response>
    /// <response code="400">The variant fields are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The product variant does not exist.</response>
    /// <response code="409">The existing default variant cannot be unset without selecting a replacement.</response>
    /// <response code="500">The server could not update the variant.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ProductVariantById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Catalog.ProductVariantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid productId, [FromRoute] Guid variantId, [FromBody] PutDTOs.Catalog.UpdateProductVariantRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PutDTOs.Catalog.UpdateProductVariantRequest, DTOs.Catalog.ProductVariantInput>(request);

            var existing = await products.GetVariantForManagementAsync(variantId, GetActorId(), cancellationToken);
            if (existing.ProductId != productId)
                throw new NotFoundAppException();

            var serviceResult = await products.UpdateVariantAsync(variantId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Catalog.ProductVariant, DTOs.Catalog.ProductVariant>(serviceResult);
            var response = mapper.Map<DTOs.Catalog.ProductVariant, ResponseDTOs.Get.Catalog.ProductVariantResponse>(details);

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

    /// <summary>Soft-deletes a non-default product variant.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Cancels the delete request.</param>
    /// <response code="200">The variant was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The variant does not exist.</response>
    /// <response code="409">The default variant cannot be deleted.</response>
    /// <response code="500">The server could not delete the variant.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpDelete(ApiRoutes.ProductVariantById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] DeleteDTOs.Catalog.DeleteProductVariantRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<DeleteDTOs.Catalog.DeleteProductVariantRequest, DTOs.Catalog.DeleteProductVariantInput>(request);

            var existing = await products.GetVariantForManagementAsync(routeInput.VariantId, GetActorId(), cancellationToken);
            if (existing.ProductId != routeInput.ProductId)
                throw new NotFoundAppException();
            await products.DeleteVariantAsync(routeInput.VariantId, GetActorId(), cancellationToken);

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
