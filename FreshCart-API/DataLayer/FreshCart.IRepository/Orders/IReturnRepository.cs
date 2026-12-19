using FreshCart.Common.Contracts;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IReturnRepository
{
    /// <summary>Returns the chronological, attributed history of one authorized return request.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="returnId">Return Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnEvent>> GetHistoryAsync(IUnitOfWork unitOfWork, Guid returnId);

    /// <summary>Appends one immutable return transition in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="returnId">Return Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateHistoryAsync(IUnitOfWork unitOfWork, Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId);

    /// <summary>Reads one shop return policy.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ReturnPolicyRecord?> GetPolicyAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Creates one return policy row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="json">Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreatePolicyAsync(IUnitOfWork unitOfWork, Guid id, Guid shopId, string json, Guid actorUserId);

    /// <summary>Updates one return policy row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="json">Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> UpdatePolicyAsync(IUnitOfWork unitOfWork, Guid shopId, string json, Guid actorUserId);

    /// <summary>Reads historical item and delivery context for an authorized order.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnItemContext>> GetItemsAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Lists returns for an authorized order.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByOrderAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Lists returns for an authorized shop.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Pages the return requests of one shop already authorized by the service; search, filters, order and one page come from one procedure that also counts the matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status filter, or null for every status.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.ReturnPageRecord>> GetShopPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status);

    /// <summary>Reads and locks one return request.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ReturnRecord?> GetAsync(IUnitOfWork unitOfWork, Guid id);

    /// <summary>Creates a pending return request.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.ReturnRecord item, Guid actorUserId);

    /// <summary>Updates one return workflow state and its linked pending refund.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="note">Note.</param>
    /// <param name="refundId">Refund Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> UpdateAsync(IUnitOfWork unitOfWork, Guid id, byte status, string? note, Guid? refundId, Guid actorUserId);
}
