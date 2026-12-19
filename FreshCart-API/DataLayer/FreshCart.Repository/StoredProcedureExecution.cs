using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using System.Data;

namespace FreshCart.Repository;

/// <summary>Executes a single write procedure and reads its concurrency outcome.</summary>
public static class StoredProcedureExecution
{
    /// <summary>Runs a write on the unit of work's connection and transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="procedure">Name from the central <see cref="StoredProcedures"/> catalog.</param>
    /// <param name="parameters">Explicit input parameters for this write.</param>
    /// <returns>True when the procedure reports a successful write; false when its predicate did not match.</returns>
    public static async Task<bool> ExecuteAsync(IUnitOfWork unitOfWork, string procedure, object parameters)
    {
        var commandParameters = new DynamicParameters(parameters);
        commandParameters.Add(PersistenceParameters.Succeeded, value: false, dbType: DbType.Boolean, direction: ParameterDirection.InputOutput);

        await unitOfWork.Connection.ExecuteAsync(
            procedure,
            commandParameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);

        return commandParameters.Get<bool>(PersistenceParameters.Succeeded);
    }
}
