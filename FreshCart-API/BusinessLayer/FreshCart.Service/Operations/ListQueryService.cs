using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;

namespace FreshCart.Service.Operations;
public sealed class ListQueryService(
    ICoreServices coreServices,
    IListQueryRepository lists,
    IShopRepository shops
)
    : ServiceBase(coreServices), IListQueryService
{
    public async Task<PageResult<DTOs.Orders.OrderLookupResult>> OrdersAsync(DTOs.Orders.OrderPageInput request, bool isPlatformAdmin)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(isPlatformAdmin, AppErrorCodes.Forbidden);

        Validate(request);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<PageResult<Entities.Orders.OrderLookupResult>, PageResult<DTOs.Orders.OrderLookupResult>>(await lists.OrdersAsync(unitOfWork, request, isPlatformAdmin));
    }

    public async Task<PageResult<DTOs.Orders.OrderSummary>> MineAsync(DTOs.Orders.OrderPageInput request, Guid userId)
    {
        Validate(request);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<PageResult<Entities.Orders.OrderSummary>, PageResult<DTOs.Orders.OrderSummary>>(await lists.MineAsync(unitOfWork, request, userId));
    }

    public async Task<PageResult<DTOs.Catalog.Product>> ProductsAsync(DTOs.Catalog.ProductPageInput request)
    {
        Validate(request);
        Guard.ThrowIf<ValidationAppException>(request.MinimumPrice > request.MaximumPrice, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<PageResult<Entities.Catalog.Product>, PageResult<DTOs.Catalog.Product>>(await lists.ProductsAsync(unitOfWork, request));
    }

    public async Task<PageResult<DTOs.Marketplace.ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        Validate(request);

        return Mapper.Map<PageResult<Entities.Marketplace.ShopMemberCandidate>, PageResult<DTOs.Marketplace.ShopMemberCandidate>>(await lists.CandidatesAsync(unitOfWork, shopId, request, actorUserId));
    }

    /// <summary>Checks the paging rules and trims the search query.</summary>
    /// <param name="request">The page request; its query is trimmed in place.</param>
    private static void Validate(PageRequest request)
    {
        Guard.ThrowIf<ValidationAppException>(request.Page is < 1 or > PagingPolicy.MaximumPage || request.PageSize is < 1 or > PagingPolicy.MaximumSize || request.Query?.Length > PagingPolicy.MaximumQueryLength, AppErrorCodes.Validation);

        request.Query = request.Query?.Trim();
    }
}
