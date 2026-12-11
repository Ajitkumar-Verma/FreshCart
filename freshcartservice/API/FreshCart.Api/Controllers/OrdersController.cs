using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using ResponseDTOs = FreshCart.Common.Responses;
using GetDTOs = FreshCart.Common.Requests.Get;
using PostDTOs = FreshCart.Common.Requests.Post;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Validation;
using FreshCart.IService.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FreshCart.Api.Controllers;
/// <summary>Provides customer order history and cancellation workflows.</summary>
/// <param name="orders">Orders.</param>
/// <param name="directPurchases">Direct Purchases.</param>
/// <param name="localizer">Localizer.</param>
/// <param name="logger">Logger.</param>
/// <param name="mapper">Projects explicit input and response contracts.</param>
[ApiController]
[Authorize]
[Route(ApiRoutes.Orders)]
public sealed class OrdersController(IOrderService orders, IDirectPurchaseService directPurchases, IErrorLocalizer localizer, ILogger<OrdersController> logger, IMapper mapper) : ApiControllerBase(localizer, logger)
{
    /// <summary>Searches customer orders by order number, customer name, email or purchased product name.</summary>
    /// <param name="request">Optional two to 160 character query or exact order ID; omit to list recent orders.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Up to 20 recent matching orders with customer and product labels.</response>
    /// <response code="400">The search query is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator access is required.</response>
    /// <response code="500">Orders could not be searched.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderSearch)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.OrderLookupResultResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Search([FromQuery] GetDTOs.Validation.SearchRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Validation.SearchRequest, DTOs.Validation.LookupInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await orders.SearchAsync(requestDto.Query, User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Orders.OrderLookupResult>, IReadOnlyList<DTOs.Orders.OrderLookupResult>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.OrderLookupResult>, IReadOnlyList<ResponseDTOs.Get.Orders.OrderLookupResultResponse>>(details);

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

    /// <summary>Gets payment status for an order owned by the current customer or visible to a platform administrator.</summary>
    /// <param name="orderId">Order GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns payment method, status, amount, and receipt reference.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The current customer does not own the order.</response>
    /// <response code="404">Order or payment was not found.</response>
    /// <response code="500">Payment status could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderPayment)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.PaymentRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPayment([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await orders.GetPaymentAsync(orderId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), cancellationToken);
            var details = mapper.Map<Entities.Orders.PaymentRecord, DTOs.Orders.PaymentRecord>(serviceResult);
            var response = mapper.Map<DTOs.Orders.PaymentRecord, ResponseDTOs.Get.Orders.PaymentRecordResponse>(details);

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

    /// <summary>Records externally verified cash-on-delivery collection after an order is delivered.</summary>
    /// <param name="orderId">Order GUID.</param>
    /// <param name="request">Receipt identifier recorded by the platform administrator.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Payment reconciled as paid.</response>
    /// <response code="400">Receipt reference is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Platform administrator role is required.</response>
    /// <response code="404">Order or payment was not found.</response>
    /// <response code="409">The order is not delivered or payment is no longer pending COD.</response>
    /// <response code="500">Payment could not be reconciled.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.OrderCashPaymentConfirm)]
    [Authorize(Roles = AppRoles.PlatformAdmin)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.PaymentRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ConfirmCashPayment([FromRoute] Guid orderId, [FromBody] PostDTOs.Orders.ConfirmCashPaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.ConfirmCashPaymentRequest, DTOs.Orders.CashPaymentConfirmationInput>(request);

            var serviceResult = await orders.ConfirmCashPaymentAsync(orderId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.PaymentRecord, DTOs.Orders.PaymentRecord>(serviceResult);
            var response = mapper.Map<DTOs.Orders.PaymentRecord, ResponseDTOs.Get.Orders.PaymentRecordResponse>(details);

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

    /// <summary>Verifies the Razorpay checkout signature and marks an owned order as paid.</summary>
    /// <param name="orderId">Order GUID.</param>
    /// <param name="request">Razorpay order, payment, and signature values returned by Checkout.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.OrderRazorpayVerify)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.PaymentRecordResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> VerifyRazorpayPayment(Guid orderId, [FromBody] PostDTOs.Orders.VerifyRazorpayPaymentRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.VerifyRazorpayPaymentRequest, DTOs.Orders.RazorpayVerificationInput>(request);

            var serviceResult = await orders.ConfirmRazorpayPaymentAsync(orderId, requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.PaymentRecord, DTOs.Orders.PaymentRecord>(serviceResult);
            var response = mapper.Map<DTOs.Orders.PaymentRecord, ResponseDTOs.Get.Orders.PaymentRecordResponse>(details);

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

    /// <summary>Creates an order from the authenticated customer's cart.</summary>
    /// <param name="request">Address, one branch and slot per shop, optional global coupon, and COD payment method.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Order created with server-calculated totals and stock deducted.</response>
    /// <response code="400">Checkout details or payment method are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The delivery address does not exist for this customer.</response>
    /// <response code="409">Cart, stock, delivery coverage, coupon, or slot is no longer valid.</response>
    /// <response code="500">The order could not be created.</response>
    /// <response code="503">Online payment is not configured or its provider is unavailable.</response>
    /// <returns>The operation result.</returns>
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
    [HttpPost(ApiRoutes.Checkout)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderSummaryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Checkout([FromBody] PostDTOs.Orders.CheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.CheckoutRequest, DTOs.Orders.CheckoutInput>(request);

            var created = await orders.CheckoutAsync(requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { orderId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Orders.OrderSummary, ResponseDTOs.Get.Orders.OrderSummaryResponse>(mapper.Map<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>(created)), StatusCodes.Status201Created));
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

    /// <summary>Lists orders placed by the authenticated customer.</summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns the customer's orders.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="500">Orders could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ResponseDTOs.Get.Orders.OrderSummaryResponse>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetMine(CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await orders.GetMineAsync(GetActorId(), cancellationToken);
            var details = mapper.Map<IReadOnlyList<Entities.Orders.OrderSummary>, IReadOnlyList<DTOs.Orders.OrderSummary>>(serviceResult);
            var response = mapper.Map<IReadOnlyList<DTOs.Orders.OrderSummary>, IReadOnlyList<ResponseDTOs.Get.Orders.OrderSummaryResponse>>(details);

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

    /// <summary>Gets an order owned by the current customer or visible to a platform administrator.</summary>
    /// <param name="orderId">Order GUID.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns the order.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The current customer does not own the order.</response>
    /// <response code="404">The order does not exist.</response>
    /// <response code="500">The order could not be retrieved.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.OrderById)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderDetailResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetById([FromRoute] Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            var serviceResult = await orders.GetByIdAsync(orderId, GetActorId(), User.IsInRole(AppRoles.PlatformAdmin), User.IsInRole(AppRoles.ShopOwner) || User.IsInRole(AppRoles.ShopStaff), cancellationToken);
            var details = mapper.Map<Entities.Orders.OrderDetail, DTOs.Orders.OrderDetail>(serviceResult);
            var response = mapper.Map<DTOs.Orders.OrderDetail, ResponseDTOs.Get.Orders.OrderDetailResponse>(details);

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

    /// <summary>Copies still-available products from a previous order into the current cart.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Returns the updated cart and any products that are no longer available.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">The current user does not own the order.</response>
    /// <response code="404">The order does not exist.</response>
    /// <response code="500">The cart could not be updated.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.OrderReorder)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.ReorderResultResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Reorder([FromRoute] PostDTOs.Orders.OrderReorderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Orders.OrderReorderRequest, DTOs.Orders.OrderReorderInput>(request);

            var serviceResult = await orders.ReorderAsync(routeInput.OrderId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.ReorderResult, DTOs.Orders.ReorderResult>(serviceResult);
            var response = mapper.Map<DTOs.Orders.ReorderResult, ResponseDTOs.Get.Orders.ReorderResultResponse>(details);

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

    /// <summary>Cancels an order while it is new or confirmed.</summary>
    /// <param name="request">Identifiers bound from the existing route.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">The order was cancelled.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The order does not exist for this customer.</response>
    /// <response code="409">The order is too far along to cancel.</response>
    /// <response code="500">The order could not be cancelled.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.OrderById + "/cancel")]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Cancel([FromRoute] PostDTOs.Orders.CancelOrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var routeInput = mapper.Map<PostDTOs.Orders.CancelOrderRequest, DTOs.Orders.CancelOrderInput>(request);

            var serviceResult = await orders.CancelAsync(routeInput.OrderId, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>(serviceResult);
            var response = mapper.Map<DTOs.Orders.OrderSummary, ResponseDTOs.Get.Orders.OrderSummaryResponse>(details);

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

    /// <summary>Previews current checkout totals without placing an order.</summary>
    /// <param name="request">Address, delivery selections, coupon, and payment method.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Current checkout totals, subject to revalidation on purchase.</response>
    /// <response code="400">Invalid checkout selections.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The customer's address is missing.</response>
    /// <response code="409">Cart, stock, delivery, or coupon is unavailable.</response>
    /// <response code="500">Preview could not be calculated.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.CheckoutPreview)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.CheckoutQuoteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Preview([FromBody] PostDTOs.Orders.PreviewCheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.PreviewCheckoutRequest, DTOs.Orders.CheckoutInput>(request);

            var serviceResult = await orders.PreviewAsync(requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.CheckoutQuote, DTOs.Orders.CheckoutQuote>(serviceResult);
            var response = mapper.Map<DTOs.Orders.CheckoutQuote, ResponseDTOs.Get.Orders.CheckoutQuoteResponse>(details);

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

    /// <summary>Gets server-priced item details for direct purchase without accessing the saved cart.</summary>
    /// <param name="request">Selected variant and quantity.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Selected item with current server price.</response>
    /// <response code="400">The selected variant or quantity is invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The selected product is no longer publicly available.</response>
    /// <response code="500">The purchase operation could not be completed.</response>
    /// <returns>The operation result.</returns>
    [HttpGet(ApiRoutes.DirectPurchaseItem)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Shopping.CartItemResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDirectItem([FromQuery] GetDTOs.Orders.GetDirectItemRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<GetDTOs.Orders.GetDirectItemRequest, DTOs.Orders.DirectPurchaseInput>(request);

            Response.Headers.CacheControl = HttpResponsePolicy.PrivateNoStore;

            var serviceResult = await directPurchases.GetItemAsync(requestDto, cancellationToken);
            var details = mapper.Map<Entities.Shopping.CartItem, DTOs.Shopping.CartItem>(serviceResult);
            var response = mapper.Map<DTOs.Shopping.CartItem, ResponseDTOs.Get.Shopping.CartItemResponse>(details);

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

    /// <summary>Previews a direct purchase without reserving stock or changing the saved cart.</summary>
    /// <param name="request">Selected variant and quantity, customer address, delivery selection, coupon, and payment method.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="200">Current totals for the selected item.</response>
    /// <response code="400">The purchase selection or checkout details are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The selected product or customer address is missing.</response>
    /// <response code="409">Stock, delivery, or coupon availability has changed.</response>
    /// <response code="500">The purchase operation could not be completed.</response>
    /// <returns>The operation result.</returns>
    [HttpPost(ApiRoutes.DirectCheckoutPreview)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.CheckoutQuoteResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PreviewDirect([FromBody] PostDTOs.Orders.PreviewDirectCheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.PreviewDirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>(request);

            var serviceResult = await orders.PreviewDirectAsync(requestDto, GetActorId(), cancellationToken);
            var details = mapper.Map<Entities.Orders.CheckoutQuote, DTOs.Orders.CheckoutQuote>(serviceResult);
            var response = mapper.Map<DTOs.Orders.CheckoutQuote, ResponseDTOs.Get.Orders.CheckoutQuoteResponse>(details);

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

    /// <summary>Places an order for the selected item while preserving the saved cart.</summary>
    /// <param name="request">Selected variant and quantity, customer address, delivery selection, coupon, and payment method.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <response code="201">Order created with server totals, stock deduction, payment and purchase document.</response>
    /// <response code="400">The purchase selection or checkout details are invalid.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">The selected product or customer address is missing.</response>
    /// <response code="409">Stock, delivery, or coupon availability has changed.</response>
    /// <response code="500">The purchase operation could not be completed.</response>
    /// <response code="503">Online payment is not configured or its provider is unavailable.</response>
    /// <returns>The operation result.</returns>
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
    [HttpPost(ApiRoutes.DirectCheckout)]
    [ProducesResponseType(typeof(ApiResponse<ResponseDTOs.Get.Orders.OrderSummaryResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CheckoutDirect([FromBody] PostDTOs.Orders.DirectCheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var requestDto = mapper.Map<PostDTOs.Orders.DirectCheckoutRequest, DTOs.Orders.DirectCheckoutInput>(request);

            var created = await orders.CheckoutDirectAsync(requestDto, GetActorId(), cancellationToken);

            return CreatedAtAction(nameof(GetById), new { orderId = created.Id }, CreateSuccessEnvelope(mapper.Map<DTOs.Orders.OrderSummary, ResponseDTOs.Get.Orders.OrderSummaryResponse>(mapper.Map<Entities.Orders.OrderSummary, DTOs.Orders.OrderSummary>(created)), StatusCodes.Status201Created));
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
