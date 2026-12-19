using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Operations;
public interface IListQueryRepository
{
    /// <summary>Searches all orders for an administrator with stable ordering and bounded pages.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="status">Order status filter, or null for every status.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.OrderLookupPageRecord>> OrdersAsync(IUnitOfWork unitOfWork, PageArguments page, byte? status);

    /// <summary>Pages only the signed-in account orders with number and purchased-product search, status and date filters.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="page">Validated page, search text and sort.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="status">Order status filter, or null for every status.</param>
    /// <param name="from">First order date (UTC, inclusive), or null.</param>
    /// <param name="to">Last order date (UTC, inclusive), or null.</param>
    /// <returns>One page of rows with the total match count.</returns>
    Task<PageResult<Entities.Orders.OrderSummaryPageRecord>> MineAsync(IUnitOfWork unitOfWork, PageArguments page, Guid userId, byte? status, DateOnly? from, DateOnly? to);

    /// <summary>Pages the sellable catalog using the existing price, availability, shop and category filters.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="page">The checked page, query and sort values.</param>
    /// <param name="request">The catalog filters (shop, category, price range, availability).</param>
    /// <returns>The page with the total number of matches.</returns>
    Task<PageResult<Entities.Catalog.Product>> ProductsAsync(IUnitOfWork unitOfWork, PageArguments page, DTOs.Catalog.ProductPageInput request);

    /// <summary>Pages named accounts not already in the team under owner or Manager authorization.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="page">The checked page, query and sort values.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The page with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId);
}
