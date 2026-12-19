using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Manages shop return policies and customer return requests.</summary>
public interface IReturnService
{
    /// <summary>Reads an authorized shop policy; returns are disabled until configured.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnPolicy> GetPolicyAsync(Guid shopId, Guid actorUserId);

    /// <summary>Saves explicit product eligibility, return window and collection instructions for an authorized manager.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnPolicy> SetPolicyAsync(Guid shopId, DTOs.Orders.ReturnPolicyInput request, Guid actorUserId);

    /// <summary>Lists an owned order's requests and currently eligible delivered item quantities.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnOverview> GetMineAsync(Guid orderId, Guid actorUserId);

    /// <summary>Creates a return only within the configured policy and remaining purchased quantity.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnRecord> RequestAsync(Guid orderId, DTOs.Orders.ReturnCreateInput request, Guid actorUserId);

    /// <summary>Lists return requests only for a shop the actor manages.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Orders.ReturnRecord>> GetShopAsync(Guid shopId, Guid actorUserId);

    /// <summary>Pages the return requests of a shop the actor manages with server-side search, status filter and sorting.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Orders.ReturnRecord>> GetShopPageAsync(Guid shopId, DTOs.Orders.ReturnPageInput request, Guid actorUserId);

    /// <summary>Applies permitted return transitions and links received paid goods to a pending refund without executing a money transfer.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="returnId">Return Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnRecord> UpdateAsync(Guid shopId, Guid returnId, DTOs.Orders.ReturnUpdateInput request, Guid actorUserId);

    /// <summary>Requests the remaining eligible refund for received goods owned by the customer without duplicating an existing link.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="returnId">Return Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ReturnRecord> RequestRefundAsync(Guid orderId, Guid returnId, Guid actorUserId);
}
