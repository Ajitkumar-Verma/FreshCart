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
public sealed class ListQueryRepository(IUnitOfWork unitOfWork) : IListQueryRepository
{
    public Task<PageResult<Entities.Orders.OrderLookupResult>> OrdersAsync(DTOs.Orders.OrderPageInput request, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        return ReadAsync<Entities.Orders.OrderLookupResult>(StoredProcedure.ListingOrders, new
        {
            Status = request.Status,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<Entities.Orders.OrderSummary>> MineAsync(DTOs.Orders.OrderPageInput request, Guid userId, CancellationToken cancellationToken = default)
    {
        return ReadAsync<Entities.Orders.OrderSummary>(StoredProcedure.ListingMine, new
        {
            Status = request.Status,
            UserId = userId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<Entities.Catalog.Product>> ProductsAsync(DTOs.Catalog.ProductPageInput request, CancellationToken cancellationToken = default)
    {
        return ReadAsync<Entities.Catalog.Product>(StoredProcedure.ListingProducts, new
        {
            request.ShopId,
            request.CategoryId,
            Search = request.Query,
            request.MinimumPrice,
            request.MaximumPrice,
            request.AvailableOnly,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return ReadAsync<Entities.Marketplace.ShopMemberCandidate>(StoredProcedure.ListingCandidates, new
        {
            ShopId = shopId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    private async Task<PageResult<T>> ReadAsync<T>(string procedure, object parameters, PageRequest request, CancellationToken cancellationToken)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: procedure,
            parameters: parameters,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        var rows = (await connection.QueryAsync<T>(command)).AsList();

        return new PageResult<T>
        {
            Items = rows.Take(request.PageSize).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            HasMore = rows.Count > request.PageSize
        };
    }
}
