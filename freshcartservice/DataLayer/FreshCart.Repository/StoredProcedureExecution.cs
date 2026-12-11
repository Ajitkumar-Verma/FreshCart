using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using System.Data;

namespace FreshCart.Repository;

/// <summary>Executes a single write procedure and reads its concurrency outcome.</summary>
public static class StoredProcedureExecution
{
    /// <summary>Runs a write using the current unit-of-work connection and transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="procedure">Name from the central stored procedure catalog.</param>
    /// <param name="parameters">Explicit input parameters for this write.</param>
    /// <param name="cancellationToken">Cancels the database command.</param>
    /// <returns>True when the procedure reports a successful write; false when its predicate did not match.</returns>
    public static async Task<bool> ExecuteAsync(IUnitOfWork unitOfWork, string procedure, object parameters, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var commandParameters = new DynamicParameters(parameters);
        commandParameters.Add(PersistenceParameters.Succeeded, value: false, dbType: DbType.Boolean, direction: ParameterDirection.InputOutput);
        var command = new CommandDefinition(
            commandText: procedure,
            parameters: commandParameters,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);

        return commandParameters.Get<bool>(PersistenceParameters.Succeeded);
    }
}
