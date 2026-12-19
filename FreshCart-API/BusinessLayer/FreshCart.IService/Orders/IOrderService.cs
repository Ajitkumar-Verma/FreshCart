using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Places, pays for, cancels and tracks customer orders, including shop fulfilment and substitution decisions.</summary>
public interface IOrderService
{
    /// <summary>Records an administrator-confirmed collection for the full outstanding revised balance.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDocument> ConfirmRevisionBalanceAsync(Guid orderId, DTOs.Orders.RevisionBalanceInput request, Guid actorUserId);
    /// <summary>Returns replacement proposals after verifying the caller's order access.</summary>
    /// <param name="shopOrderId">Shop order containing the proposals.</param>
    /// <param name="actorUserId">Account requesting access to the order.</param>
    /// <returns>The visible proposals, or an empty collection when none exist.</returns>
    Task<IReadOnlyList<DTOs.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, Guid actorUserId);

    /// <summary>Validates shop permissions and creates a priced replacement proposal.</summary>
    /// <param name="shopOrderId">Shop order containing the item to replace.</param>
    /// <param name="request">Replacement item, quantity and explanation.</param>
    /// <param name="actorUserId">Shop account proposing the replacement.</param>
    /// <returns>Completion of the validated proposal workflow.</returns>
    Task ProposeSubstitutionAsync(Guid shopOrderId, DTOs.Orders.SubstitutionProposalInput request, Guid actorUserId);

    /// <summary>Applies the purchaser's decision with authorized stock, price and invoice changes.</summary>
    /// <param name="shopOrderId">Shop order containing the proposal.</param>
    /// <param name="proposalId">Pending proposal being decided.</param>
    /// <param name="approve">True to approve; false to decline.</param>
    /// <param name="actorUserId">Purchaser making the decision.</param>
    /// <returns>Completion of the decision and its related order changes.</returns>
    Task DecideSubstitutionAsync(Guid shopOrderId, Guid proposalId, bool approve, Guid actorUserId);

    /// <summary>Returns the owned durable checkout request status without placing or charging an order.</summary>
    /// <param name="requestId">Request Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutRequestStatus> GetCheckoutStatusAsync(Guid requestId, Guid actorUserId);

    /// <summary>Returns recent or matching orders with customer and product labels only after platform administrator access is verified.</summary>
    /// <param name="query">Query.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.OrderLookupResult>> SearchAsync(string? query, bool isPlatformAdmin);

    /// <summary>Calculates direct-purchase totals from a selected variant without reserving stock, charging, or accessing the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutQuote> PreviewDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId);

    /// <summary>Purchases the selected variant with normal stock, delivery, payment and document rules while preserving the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderSummary> CheckoutDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId);

    /// <summary>Calculates checkout totals and validates current availability without reserving stock or charging the customer.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutQuote> PreviewAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId);

    /// <summary>Lists orders belonging to the authenticated customer.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.OrderSummary>> GetMineAsync(Guid actorUserId);

    /// <summary>Creates an order from the authenticated user's cart and server-validated delivery selection.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderSummary> CheckoutAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId);

    /// <summary>Returns payment status after verifying order ownership or platform administration access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.PaymentRecord> GetPaymentAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Confirms an unpaid cash-on-delivery receipt only when all non-cancelled shipments are delivered.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.PaymentRecord> ConfirmCashPaymentAsync(Guid orderId, DTOs.Orders.CashPaymentConfirmationInput request, Guid actorUserId);

    /// <summary>Verifies a Razorpay payment and atomically records its customer notification.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.PaymentRecord> ConfirmRazorpayPaymentAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId);

    /// <summary>Gets full purchase details for the owner or administrator, or only managed shop rows for an operator.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="isShopOperator">Is Shop Operator.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDetail> GetByIdAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, bool isShopOperator);

    /// <summary>Copies available products from a customer's previous order into their current cart.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReorderResult> ReorderAsync(Guid orderId, Guid actorUserId);

    /// <summary>Lists customer orders routed to a shop managed by the authenticated user.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, Guid actorUserId);

    /// <summary>Pages the orders assigned to one shop with server-side search, status filter and sorting.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Orders.ShopOrderSummary>> GetShopOrderPageAsync(Guid shopId, DTOs.Orders.ShopOrderPageInput request, Guid actorUserId);

    /// <summary>Updates a shop order, records history and queues customer updates; repeating the current state creates no event.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ShopOrderSummary> UpdateShopOrderStatusAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.OrderStatusInput request, Guid actorUserId);

    /// <summary>Cancels an eligible customer order without deleting its history.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderSummary> CancelAsync(Guid orderId, Guid actorUserId);
}
