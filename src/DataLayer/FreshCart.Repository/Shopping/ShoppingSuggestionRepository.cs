using System.Data;
using Dapper;
using FreshCart.Common.Catalog;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class ShoppingSuggestionRepository(IUnitOfWork unitOfWork) : IShoppingSuggestionRepository
{
    public Task<ShoppingPreference?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<ShoppingPreference>(new CommandDefinition(commandText: ShoppingSuggestionsProcedures.Get, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<IReadOnlyList<Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<Product>>(async (connection, transaction) => (await connection.QueryAsync<Product>(new CommandDefinition(commandText: ShoppingSuggestionsProcedures.Suggest, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    public Task CreateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ShoppingSuggestionsProcedures.Create, new { UserId = userId, RecommendationsEnabled = enabled }, cancellationToken);
    }

    public Task UpdateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ShoppingSuggestionsProcedures.Update, new { UserId = userId, RecommendationsEnabled = enabled }, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ShoppingSuggestionsProcedures.Delete, new { UserId = userId }, cancellationToken);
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
