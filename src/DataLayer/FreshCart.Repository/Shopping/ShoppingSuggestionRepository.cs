using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class ShoppingSuggestionRepository(IUnitOfWork unitOfWork) : IShoppingSuggestionRepository
{
    public async Task<Entities.Shopping.ShoppingPreference?> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.ShoppingPreference>(new CommandDefinition(
            commandText: StoredProcedure.ShoppingSuggestionsGet,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<Entities.Catalog.Product>(new CommandDefinition(
            commandText: StoredProcedure.ShoppingSuggestionsSuggest,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    public Task CreateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsCreate, new
        {
            UserId = userId,
            RecommendationsEnabled = enabled
        }, cancellationToken);
    }

    public Task UpdateAsync(Guid userId, bool enabled, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsUpdate, new
        {
            UserId = userId,
            RecommendationsEnabled = enabled
        }, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ShoppingSuggestionsDelete, new
        {
            UserId = userId
        }, cancellationToken);
    }

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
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
        await connection.ExecuteAsync(command);
    }
}
