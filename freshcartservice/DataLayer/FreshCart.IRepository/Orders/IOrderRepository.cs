using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IOrderRepository
{
    /// <summary>Reads recorded replacement proposals for one shop order.</summary>
    /// <param name="shopOrderId">Shop order whose proposals are requested.</param>
    /// <param name="cancellationToken">Cancels the database operation.</param>
    /// <returns>The recorded proposals, or an empty collection when none exist.</returns>
    Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Inserts an immutable replacement proposal with its price snapshot.</summary>
    /// <param name="proposal">Proposal containing the service-generated row identifier and snapshots.</param>
    /// <param name="actorUserId">Account responsible for creating the proposal.</param>
    /// <param name="cancellationToken">Cancels the database operation.</param>
    /// <returns>Completion of the proposal insert.</returns>
    Task CreateSubstitutionAsync(Entities.Orders.SubstitutionProposal proposal, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Records a decision only while the proposal remains pending.</summary>
    /// <param name="proposalId">Pending proposal to update.</param>
    /// <param name="status">Validated decision status.</param>
    /// <param name="actorUserId">Account recording the decision.</param>
    /// <param name="cancellationToken">Cancels the database operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> DecideSubstitutionAsync(Guid proposalId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns bounded recent orders or matches by order number, ID, purchaser name, email or purchased product name.</summary>
    /// <param name="query">Query.</param>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(string query, int take, CancellationToken cancellationToken = default);

    /// <summary>Returns orders created by one customer.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates the customer order header.</summary>
    /// <param name="order">Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Entities.Orders.OrderCreateCommand order, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one shop order under the customer order.</summary>
    /// <param name="shopOrder">Shop Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateShopOrderAsync(Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one immutable order item snapshot.</summary>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(Entities.Orders.OrderItemCreateCommand item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates the pending payment record selected at checkout.</summary>
    /// <param name="payment">Payment.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreatePaymentAsync(Entities.Orders.PaymentCreateCommand payment, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the payment record for an order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord?> GetPaymentByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Marks a pending COD payment received and records the external receipt reference.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="receiptReference">Receipt Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmCashPaymentAsync(Guid orderId, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Marks a pending gateway payment received and returns it when the update succeeds.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmRazorpayPaymentAsync(Guid orderId, string paymentId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Records coupon use for one successfully created order.</summary>
    /// <param name="usage">Usage.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateCouponUsageAsync(Entities.Orders.CouponUsageCreateCommand usage, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Finds an order belonging to a customer or platform administration scope.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary?> GetByIdAsync(Guid orderId, Guid? userId, CancellationToken cancellationToken = default);

    /// <summary>Lists orders for one shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Lists child shop orders for one customer order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns immutable line item snapshots for one shop order.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderItemSummary>> GetItemsByShopOrderIdAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Returns branch and variant quantities to restore if a customer cancels their order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByOrderIdAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns branch and variant quantities to restore if a shop order is cancelled.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByShopOrderIdAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Finds the shop order row and its parent order for authorization and transitions.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShopOrderSummary?> GetShopOrderAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Sets the status on one shop order.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateShopOrderStatusAsync(Guid shopOrderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets the parent order status and captures its audit note.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetOrderStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets the payment status for all active payment records of an order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetPaymentStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Sets the payment status on the parent customer order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetOrderPaymentStatusAsync(Guid orderId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Inserts a status history record for one customer or shop order transition.</summary>
    /// <param name="historyId">History Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <param name="customerNote">Customer Note.</param>
    /// <returns>The operation result.</returns>
    Task CreateStatusHistoryAsync(Guid historyId, Guid orderId, Guid? shopOrderId, byte status, string? note, Guid actorUserId, CancellationToken cancellationToken = default, string? customerNote = null);
}
