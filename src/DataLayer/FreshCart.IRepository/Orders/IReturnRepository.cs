using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IReturnRepository
{
    /// <summary>Returns the chronological, attributed history of one authorized return request.</summary>
    /// <param name="returnId">Return Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnEvent>> GetHistoryAsync(Guid returnId, CancellationToken cancellationToken = default);

    /// <summary>Appends one immutable return transition in the current transaction.</summary>
    /// <param name="id">Id.</param>
    /// <param name="returnId">Return Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateHistoryAsync(Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads one shop return policy.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ReturnPolicyRecord?> GetPolicyAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Creates one return policy row.</summary>
    /// <param name="id">Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="json">Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreatePolicyAsync(Guid id, Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one return policy row.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="json">Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> UpdatePolicyAsync(Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads historical item and delivery context for an authorized order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnItemContext>> GetItemsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists returns for an authorized order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists returns for an authorized shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks one return request.</summary>
    /// <param name="id">Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ReturnRecord?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Creates a pending return request.</summary>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateAsync(Entities.Orders.ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one return workflow state and its linked pending refund.</summary>
    /// <param name="id">Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> UpdateAsync(Guid id, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default);
}
