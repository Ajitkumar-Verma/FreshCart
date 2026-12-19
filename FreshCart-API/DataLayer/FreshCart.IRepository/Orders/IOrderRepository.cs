using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Orders;
public interface IOrderRepository
{
    /// <summary>Reads recorded replacement proposals for one shop order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrderId">Shop order whose proposals are requested.</param>
    /// <returns>The recorded proposals, or an empty collection when none exist.</returns>
    Task<IReadOnlyList<Entities.Orders.SubstitutionProposal>> GetSubstitutionsAsync(IUnitOfWork unitOfWork, Guid shopOrderId);

    /// <summary>Inserts an immutable replacement proposal with its price snapshot.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="proposal">Proposal containing the service-generated row identifier and snapshots.</param>
    /// <param name="actorUserId">Account responsible for creating the proposal.</param>
    /// <returns>Completion of the proposal insert.</returns>
    Task CreateSubstitutionAsync(IUnitOfWork unitOfWork, Entities.Orders.SubstitutionProposal proposal, Guid actorUserId);

    /// <summary>Records a decision only while the proposal remains pending.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="proposalId">Pending proposal to update.</param>
    /// <param name="status">Validated decision status.</param>
    /// <param name="actorUserId">Account recording the decision.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> DecideSubstitutionAsync(IUnitOfWork unitOfWork, Guid proposalId, byte status, Guid actorUserId);

    /// <summary>Returns bounded recent orders or matches by order number, ID, purchaser name, email or purchased product name.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="query">Query.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderLookupResult>> SearchAsync(IUnitOfWork unitOfWork, string query, int take);

    /// <summary>Returns orders created by one customer.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderSummary>> GetByUserAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Creates the customer order header.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="order">Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderCreateCommand order, Guid actorUserId);

    /// <summary>Creates one shop order under the customer order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrder">Shop Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateShopOrderAsync(IUnitOfWork unitOfWork, Entities.Orders.ShopOrderCreateCommand shopOrder, Guid actorUserId);

    /// <summary>Creates one immutable order item snapshot.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateItemAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderItemCreateCommand item, Guid actorUserId);

    /// <summary>Creates the pending payment record selected at checkout.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="payment">Payment.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreatePaymentAsync(IUnitOfWork unitOfWork, Entities.Orders.PaymentCreateCommand payment, Guid actorUserId);

    /// <summary>Returns the payment record for an order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord?> GetPaymentByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Marks a pending COD payment received and records the external receipt reference.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="receiptReference">Receipt Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmCashPaymentAsync(IUnitOfWork unitOfWork, Guid orderId, string receiptReference, Guid actorUserId);

    /// <summary>Marks a pending gateway payment received and returns it when the update succeeds.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> ConfirmRazorpayPaymentAsync(IUnitOfWork unitOfWork, Guid orderId, string paymentId, Guid actorUserId);

    /// <summary>Records coupon use for one successfully created order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="usage">Usage.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateCouponUsageAsync(IUnitOfWork unitOfWork, Entities.Orders.CouponUsageCreateCommand usage, Guid actorUserId);

    /// <summary>Finds an order belonging to a customer or platform administration scope.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderSummary?> GetByIdAsync(IUnitOfWork unitOfWork, Guid orderId, Guid? userId);

    /// <summary>Lists orders for one shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Pages the orders of one shop already authorized by the service; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status filter, or null for every status.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.ShopOrderPageRecord>> GetShopOrderPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status);

    /// <summary>Lists child shop orders for one customer order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ShopOrderSummary>> GetShopOrdersByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Returns immutable line item snapshots for one shop order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderItemSummary>> GetItemsByShopOrderIdAsync(IUnitOfWork unitOfWork, Guid shopOrderId);

    /// <summary>Returns branch and variant quantities to restore if a customer cancels their order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByOrderIdAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Returns branch and variant quantities to restore if a shop order is cancelled.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderStockLine>> GetStockLinesByShopOrderIdAsync(IUnitOfWork unitOfWork, Guid shopOrderId);

    /// <summary>Finds the shop order row and its parent order for authorization and transitions.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShopOrderSummary?> GetShopOrderAsync(IUnitOfWork unitOfWork, Guid shopOrderId);

    /// <summary>Sets the status on one shop order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateShopOrderStatusAsync(IUnitOfWork unitOfWork, Guid shopOrderId, byte status, Guid actorUserId);

    /// <summary>Sets the parent order status and captures its audit note.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetOrderStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId);

    /// <summary>Sets the payment status for all active payment records of an order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetPaymentStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId);

    /// <summary>Sets the payment status on the parent customer order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetOrderPaymentStatusAsync(IUnitOfWork unitOfWork, Guid orderId, byte status, Guid actorUserId);

    /// <summary>Inserts a status history record for one customer or shop order transition.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="historyId">History Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="customerNote">Customer Note.</param>
    /// <returns>The operation result.</returns>
    Task CreateStatusHistoryAsync(IUnitOfWork unitOfWork, Guid historyId, Guid orderId, Guid? shopOrderId, byte status, string? note, Guid actorUserId, string? customerNote = null);
}
