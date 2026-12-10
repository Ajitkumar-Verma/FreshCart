using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class ShoppingSuggestionRepository(IUnitOfWork unitOfWork) : IShoppingSuggestionRepository
{
    public Task<Entities.Shopping.ShoppingPreference?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<Entities.Shopping.ShoppingPreference>(new CommandDefinition(commandText: StoredProcedure.ShoppingSuggestionsGet, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<Entities.Catalog.Product>>(async (connection, transaction) => (await connection.QueryAsync<Entities.Catalog.Product>(new CommandDefinition(commandText: StoredProcedure.ShoppingSuggestionsSuggest, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    public Task CreateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsCreate, new { UserId = userId, RecommendationsEnabled = enabled }, cancellationToken);
    }

    public Task UpdateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsUpdate, new { UserId = userId, RecommendationsEnabled = enabled }, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsDelete, new { UserId = userId }, cancellationToken);
    }

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: procedure, parameters: parameters, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
