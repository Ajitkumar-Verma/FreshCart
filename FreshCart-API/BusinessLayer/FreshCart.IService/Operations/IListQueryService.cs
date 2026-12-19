using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Operations;
/// <summary>Paged list queries for orders, products and member candidates.</summary>
public interface IListQueryService
{
    /// <summary>Searches all orders for an administrator with stable ordering and bounded pages.</summary>
    /// <param name="request">Request.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<DTOs.Orders.OrderLookupResult>> OrdersAsync(DTOs.Orders.OrderPageInput request, bool isPlatformAdmin);

    /// <summary>Pages only the signed-in account orders with number and purchased-product filters.</summary>
    /// <param name="request">Request.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<DTOs.Orders.OrderSummary>> MineAsync(DTOs.Orders.OrderPageInput request, Guid userId);

    /// <summary>Pages the sellable catalog using the existing price, availability, shop and category filters, sorted by an allowed key.</summary>
    /// <param name="request">Request with page, page size, query, sort, direction and the catalog filters.</param>
    /// <returns>The page with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or the price range are not allowed.</exception>
    Task<PageResult<DTOs.Catalog.Product>> ProductsAsync(DTOs.Catalog.ProductPageInput request);

    /// <summary>Pages named accounts not already in the team under owner or Manager authorization.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The page with the total number of matches, sorted by name or email.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key or the direction are not allowed.</exception>
    Task<PageResult<DTOs.Marketplace.ShopMemberCandidate>> CandidatesAsync(Guid shopId, SortablePageRequest request, Guid actorUserId);
}
