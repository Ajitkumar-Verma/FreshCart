using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using Dapper;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;

namespace FreshCart.Repository.Operations;
public sealed class ListQueryRepository : IListQueryRepository
{
    public Task<PageResult<Entities.Orders.OrderLookupResult>> OrdersAsync(IUnitOfWork unitOfWork, DTOs.Orders.OrderPageInput request, bool isPlatformAdmin)
    {
        return ReadAsync<Entities.Orders.OrderLookupResult>(unitOfWork, StoredProcedures.ListingOrders, new
        {
            Status = request.Status,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request);
    }

    public Task<PageResult<Entities.Orders.OrderSummary>> MineAsync(IUnitOfWork unitOfWork, DTOs.Orders.OrderPageInput request, Guid userId)
    {
        return ReadAsync<Entities.Orders.OrderSummary>(unitOfWork, StoredProcedures.ListingMine, new
        {
            Status = request.Status,
            UserId = userId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request);
    }

    public Task<PageResult<Entities.Catalog.Product>> ProductsAsync(IUnitOfWork unitOfWork, DTOs.Catalog.ProductPageInput request)
    {
        return ReadAsync<Entities.Catalog.Product>(unitOfWork, StoredProcedures.ListingProducts, new
        {
            request.ShopId,
            request.CategoryId,
            Search = request.Query,
            request.MinimumPrice,
            request.MaximumPrice,
            request.AvailableOnly,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request);
    }

    public Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(IUnitOfWork unitOfWork, Guid shopId, PageRequest request, Guid actorUserId)
    {
        return ReadAsync<Entities.Marketplace.ShopMemberCandidate>(unitOfWork, StoredProcedures.ListingCandidates, new
        {
            ShopId = shopId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request);
    }

    private static async Task<PageResult<T>> ReadAsync<T>(IUnitOfWork unitOfWork, string procedure, object parameters, PageRequest request)
    {
        var rows = (await unitOfWork.Connection.QueryAsync<T>(
            procedure,
            parameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();

        return new PageResult<T>
        {
            Items = rows.Take(request.PageSize).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            HasMore = rows.Count > request.PageSize
        };
    }
}
