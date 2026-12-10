using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;

namespace FreshCart.Service.Operations;
public sealed class ListQueryService(IListQueryRepository lists, IShopRepository shops) : IListQueryService
{
    public Task<PageResult<Entities.Orders.OrderLookupResult>> OrdersAsync(DTOs.Orders.OrderPageInput request, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        if (!isPlatformAdmin)
            throw new ForbiddenAppException();
        Validate(request);

        return lists.OrdersAsync(request, isPlatformAdmin, cancellationToken);
    }

    public Task<PageResult<Entities.Orders.OrderSummary>> MineAsync(DTOs.Orders.OrderPageInput request, Guid userId, CancellationToken cancellationToken = default)
    {
        Validate(request);

        return lists.MineAsync(request, userId, cancellationToken);
    }

    public Task<PageResult<Entities.Catalog.Product>> ProductsAsync(DTOs.Catalog.ProductPageInput request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        if (request.MinimumPrice > request.MaximumPrice)
            throw new ValidationAppException();

        return lists.ProductsAsync(request, cancellationToken);
    }

    public async Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        Validate(request);

        return await lists.CandidatesAsync(shopId, request, actorUserId, cancellationToken);
    }

    private static void Validate(PageRequest request)
    {
        if (request.Page is < 1 or > PagingPolicy.MaximumPage || request.PageSize is < 1 or > PagingPolicy.MaximumSize || request.Query?.Length > PagingPolicy.MaximumQueryLength)
            throw new ValidationAppException();
        request.Query = request.Query?.Trim();
    }
}
