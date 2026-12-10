using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reports;

namespace FreshCart.Repository.Reports;
public sealed class ReportRepository(IUnitOfWork unitOfWork) : IReportRepository
{
    public Task<Entities.Reports.SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return GetSalesAsync(StoredProcedure.ReportsGetPlatformSales, null, fromDate, toDate, cancellationToken);
    }

    public Task<Entities.Reports.SalesSummary> GetShopSalesAsync(Guid shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return GetSalesAsync(StoredProcedure.ReportsGetShopSales, shopId, fromDate, toDate, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Reports.PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReportsGetPopularProducts, parameters: new { ShopId = shopId, FromDate = fromDate, ToDate = toDate, Take = take }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Reports.PopularProductReportItem>(command)).AsList();
        }, cancellationToken);
    }

    public Task<Entities.Reports.OperationalMetrics> GetOperationsAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleAsync<Entities.Reports.OperationalMetrics>(new CommandDefinition(commandText: StoredProcedure.ReportsGetOperations, parameters: new { ShopId = shopId, FromDate = fromDate.Date, ToDate = toDate.Date }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Reports.OperationalMoney>> GetOperationsMoneyAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return ReadOperationsAsync<Entities.Reports.OperationalMoney>(StoredProcedure.ReportsGetOperationsMoney, shopId, fromDate, toDate, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Reports.SlotUtilization>> GetSlotUtilizationAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return ReadOperationsAsync<Entities.Reports.SlotUtilization>(StoredProcedure.ReportsGetSlotUtilization, shopId, fromDate, toDate, cancellationToken);
    }

    private Task<IReadOnlyList<T>> ReadOperationsAsync<T>(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<T>>(async (connection, transaction) => (await connection.QueryAsync<T>(new CommandDefinition(commandText: procedure, parameters: new { ShopId = shopId, FromDate = fromDate.Date, ToDate = toDate.Date }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    private async Task<Entities.Reports.SalesSummary> GetSalesAsync(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var parameters = new DynamicParameters();
            parameters.Add("FromDate", fromDate);
            parameters.Add("ToDate", toDate);
            if (shopId.HasValue)
                parameters.Add("ShopId", shopId.Value);
            var command = new CommandDefinition(commandText: procedure, parameters: parameters, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QuerySingleAsync<Entities.Reports.SalesSummary>(command));
        }, cancellationToken);
    }
}
