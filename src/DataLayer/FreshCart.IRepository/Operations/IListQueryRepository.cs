using FreshCart.Common.Catalog;
using FreshCart.Common.Contracts;
using FreshCart.Common.Orders;
using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Operations;

public interface IListQueryRepository
{
    /// <summary>Searches all orders for an administrator with stable ordering and bounded pages.</summary>
    Task<PageResult<OrderLookupResult>> OrdersAsync(OrderPageRequest request, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Pages only the signed-in account orders with number and purchased-product filters.</summary>
    Task<PageResult<OrderSummary>> MineAsync(OrderPageRequest request, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Pages the sellable catalog using the existing price, availability, shop and category filters.</summary>
    Task<PageResult<Product>> ProductsAsync(ProductPageRequest request, CancellationToken cancellationToken = default);

    /// <summary>Pages named accounts not already in the team under owner or Manager authorization.</summary>
    Task<PageResult<ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
