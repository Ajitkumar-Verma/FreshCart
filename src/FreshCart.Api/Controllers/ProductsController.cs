using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using Responses = FreshCart.Common.Responses;
using RequestModels = FreshCart.Common.Requests;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.IService.Catalog;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Returns products available to shoppers.</summary>
/// <param name="products">Products.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Route(ApiRoutes.Products)]
public sealed class ProductsController(IProductService products, IErrorLocalizer localizer, ILogger<ProductsController> logger, MapsterMapper.IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Lists products from the authenticated actor's managed shops, including inactive products.</summary>
    /// <param name="cancellationToken">Cancels the authorized product query.</param>
    /// <response code="200">Products within the actor's managed shops.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Products could not be loaded.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ProductManagedList)]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Catalog.ProductResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManaged(CancellationToken cancellationToken)
    {
        try
        {
            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Catalog.Product>, IReadOnlyList<Responses.Get.Catalog.ProductResponse>>(mapper.Map<IReadOnlyList<Entities.Catalog.Product>, IReadOnlyList<DTOs.Catalog.Product>>(await products.GetManagedAsync(GetActorId(), cancellationToken))));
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

    /// <summary>Lists active products, optionally filtered by shop, category, and search text.</summary>
    /// <param name="shopId">Optional shop GUID used to limit results.</param>
    /// <param name="categoryId">Optional category GUID used to limit results.</param>
    /// <param name="search">Optional text searched against product names and descriptions.</param>
    /// <param name="minimumPrice">Optional inclusive minimum unit price.</param>
    /// <param name="maximumPrice">Optional inclusive maximum unit price.</param>
    /// <param name="availableOnly">Set true to include only products with positive branch inventory.</param>
    /// <param name="cancellationToken">Cancels the catalog query.</param>
    /// <response code="200">Returns the matching active products.</response>
    /// <response code="400">A supplied filter is invalid.</response>
    /// <response code="500">The server could not load the product catalog.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<Responses.Get.Catalog.ProductResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAvailable([FromQuery] Guid? shopId, [FromQuery] Guid? categoryId, [FromQuery] string? search, [FromQuery] decimal? minimumPrice, [FromQuery] decimal? maximumPrice, [FromQuery] bool availableOnly, CancellationToken cancellationToken)
    {
        try
        {
            var result = await products.GetAvailableAsync(shopId, categoryId, search, minimumPrice, maximumPrice, availableOnly, cancellationToken);

            return CreateSuccessResponse(mapper.Map<IReadOnlyList<DTOs.Catalog.Product>, IReadOnlyList<Responses.Get.Catalog.ProductResponse>>(mapper.Map<IReadOnlyList<Entities.Catalog.Product>, IReadOnlyList<DTOs.Catalog.Product>>(result)));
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

    /// <summary>Returns one active product by its GUID.</summary>
    /// <param name="productId">GUID of the requested product.</param>
    /// <param name="cancellationToken">Cancels the catalog query.</param>
    /// <response code="200">Returns the matching product.</response>
    /// <response code="400">The product ID is invalid.</response>
    /// <response code="404">No active product has the supplied ID.</response>
    /// <response code="500">The server could not load the product.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.ProductById)]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            var product = await products.GetByIdAsync(productId, cancellationToken);

            return product is null ? throw new FreshCart.Common.Exceptions.NotFoundAppException() : CreateSuccessResponse(mapper.Map<DTOs.Catalog.Product, Responses.Get.Catalog.ProductResponse>(mapper.Map<Entities.Catalog.Product, DTOs.Catalog.Product>(product)));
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

    /// <summary>Creates a product with its initial sellable size and price.</summary>
    /// <param name="request">Shop, category, product details, and initial variant fields.</param>
    /// <param name="cancellationToken">Cancels product creation.</param>
    /// <response code="201">The product and its initial variant were created.</response>
    /// <response code="400">The product input is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the requested shop.</response>
    /// <response code="404">The category or shop does not exist.</response>
    /// <response code="500">The server could not create the product.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.ProductResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] RequestModels.Post.Catalog.CreateProductCreateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Post.Catalog.CreateProductCreateRequest, DTOs.Catalog.ProductCreateInput>(request);

            var created = await products.CreateAsync(requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetManagedById), new { productId = created.ProductId }, CreateSuccessEnvelope(mapper.Map<DTOs.Catalog.Product, Responses.Get.Catalog.ProductResponse>(mapper.Map<Entities.Catalog.Product, DTOs.Catalog.Product>(created)), StatusCodes.Status201Created));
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

    /// <summary>Gets a product from its manager view, including products in pending shops.</summary>
    /// <param name="productId">GUID of the product to retrieve.</param>
    /// <param name="cancellationToken">Cancels the product query.</param>
    /// <response code="200">Returns the product for its shop manager.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The product does not exist.</response>
    /// <response code="500">The server could not retrieve the product.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpGet(ApiRoutes.ProductManageById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetManagedById([FromRoute] Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Product, Responses.Get.Catalog.ProductResponse>(mapper.Map<Entities.Catalog.Product, DTOs.Catalog.Product>(await products.GetManagedByIdAsync(productId, GetActorId(), cancellationToken))));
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

    /// <summary>Updates product name, category, description, and active state.</summary>
    /// <param name="productId">GUID of the product to update.</param>
    /// <param name="request">Updated product fields.</param>
    /// <param name="cancellationToken">Cancels product update.</param>
    /// <response code="200">The product was updated.</response>
    /// <response code="400">The product input is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The product or category does not exist.</response>
    /// <response code="500">The server could not update the product.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpPut(ApiRoutes.ProductById)]
    [ProducesResponseType(typeof(ApiResponse<Responses.Get.Catalog.ProductResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Update([FromRoute] Guid productId, [FromBody] RequestModels.Put.Catalog.UpdateProductUpdateRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<RequestModels.Put.Catalog.UpdateProductUpdateRequest, DTOs.Catalog.ProductUpdateInput>(request);

            return CreateSuccessResponse(mapper.Map<DTOs.Catalog.Product, Responses.Get.Catalog.ProductResponse>(mapper.Map<Entities.Catalog.Product, DTOs.Catalog.Product>(await products.UpdateAsync(productId, requestDto, GetActorId(), cancellationToken))));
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

    /// <summary>Soft-deletes a product from the active catalog.</summary>
    /// <param name="productId">GUID of the product to deactivate.</param>
    /// <param name="cancellationToken">Cancels product deletion.</param>
    /// <response code="200">The product was soft-deleted.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The caller cannot manage the product's shop.</response>
    /// <response code="404">The product does not exist.</response>
    /// <response code="500">The server could not delete the product.</response>
    /// <returns>The operation result.</returns>
    [Authorize(Roles = AppRoles.ShopOwner + "," + AppRoles.ShopStaff + "," + AppRoles.PlatformAdmin)]
    [HttpDelete(ApiRoutes.ProductById)]
    [ProducesResponseType(typeof(ApiResponse<bool>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid productId, CancellationToken cancellationToken)
    {
        try
        {
            await products.DeleteAsync(productId, GetActorId(), cancellationToken);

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
