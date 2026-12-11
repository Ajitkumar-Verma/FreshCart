using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IOrderService
{
    /// <summary>Records an administrator-confirmed collection for the full outstanding revised balance.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderDocument> ConfirmRevisionBalanceAsync(Guid orderId, DTOs.Orders.RevisionBalanceInput request, Guid actorUserId, CancellationToken cancellationToken = default);
    /// <summary>Returns replacement proposals after verifying the caller's order access.</summary>
    /// <param name="shopOrderId">Shop order containing the proposals.</param>
    /// <param name="actorUserId">Account requesting access to the order.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The visible proposals, or an empty collection when none exist.</returns>
    Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Validates shop permissions and creates a priced replacement proposal.</summary>
    /// <param name="shopOrderId">Shop order containing the item to replace.</param>
    /// <param name="request">Replacement item, quantity and explanation.</param>
    /// <param name="actorUserId">Shop account proposing the replacement.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>Completion of the validated proposal workflow.</returns>
    Task ProposeSubstitutionAsync(Guid shopOrderId, DTOs.Orders.SubstitutionProposalInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Applies the purchaser's decision with authorized stock, price and invoice changes.</summary>
    /// <param name="shopOrderId">Shop order containing the proposal.</param>
    /// <param name="proposalId">Pending proposal being decided.</param>
    /// <param name="approve">True to approve; false to decline.</param>
    /// <param name="actorUserId">Purchaser making the decision.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>Completion of the decision and its related order changes.</returns>
    Task DecideSubstitutionAsync(Guid shopOrderId, Guid proposalId, bool approve, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the owned durable checkout request status without placing or charging an order.</summary>
    /// <param name="requestId">Request Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutRequestStatus> GetCheckoutStatusAsync(Guid requestId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns recent or matching orders with customer and product labels only after platform administrator access is verified.</summary>
    /// <param name="query">Query.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(string? query, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Calculates direct-purchase totals from a selected variant without reserving stock, charging, or accessing the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutQuote> PreviewDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Purchases the selected variant with normal stock, delivery, payment and document rules while preserving the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary> CheckoutDirectAsync(DTOs.Orders.DirectCheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Calculates checkout totals and validates current availability without reserving stock or charging the customer.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutQuote> PreviewAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists orders belonging to the authenticated customer.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetMineAsync(Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates an order from the authenticated user's cart and server-validated delivery selection.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary> CheckoutAsync(DTOs.Orders.CheckoutInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns payment status after verifying order ownership or platform administration access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord> GetPaymentAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Confirms an unpaid cash-on-delivery receipt only when all non-cancelled shipments are delivered.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord> ConfirmCashPaymentAsync(Guid orderId, DTOs.Orders.CashPaymentConfirmationInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Verifies a Razorpay payment and atomically records its customer notification.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord> ConfirmRazorpayPaymentAsync(Guid orderId, DTOs.Orders.RazorpayVerificationInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Gets full purchase details for the owner or administrator, or only managed shop rows for an operator.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="isShopOperator">Is Shop Operator.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderDetail> GetByIdAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, bool isShopOperator, CancellationToken cancellationToken = default);

    /// <summary>Copies available products from a customer's previous order into their current cart.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ReorderResult> ReorderAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists customer orders routed to a shop managed by the authenticated user.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a shop order, records history and queues customer updates; repeating the current state creates no event.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShopOrderSummary> UpdateShopOrderStatusAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.OrderStatusInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Cancels an eligible customer order without deleting its history.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary> CancelAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);
}
