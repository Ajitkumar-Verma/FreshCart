using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.Common.Reports;
using FreshCart.IRepository.Reports;

namespace FreshCart.Repository.Reports;

public sealed class ReportRepository(IUnitOfWork unitOfWork) : IReportRepository
{
    public Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return GetSalesAsync(StoredProcedure.Reports.GetPlatformSales, null, fromDate, toDate, cancellationToken);
    }

    public Task<SalesSummary> GetShopSalesAsync(Guid shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return GetSalesAsync(StoredProcedure.Reports.GetShopSales, shopId, fromDate, toDate, cancellationToken);
    }

    public async Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Reports.GetPopularProducts,
                    parameters: new
                    {
                        ShopId = shopId,
                        FromDate = fromDate,
                        ToDate = toDate,
                        Take = take
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<PopularProductReportItem>(command)).AsList();
            }, cancellationToken);
    }

    public Task<OperationalMetrics> GetOperationsAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default) =>
        unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleAsync<OperationalMetrics>(new CommandDefinition(
            commandText: StoredProcedure.Reports.GetOperations,
            parameters: new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken)), cancellationToken);

    public Task<IReadOnlyList<OperationalMoney>> GetOperationsMoneyAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default) =>
        ReadOperationsAsync<OperationalMoney>(StoredProcedure.Reports.GetOperationsMoney, shopId, fromDate, toDate, cancellationToken);

    public Task<IReadOnlyList<SlotUtilization>> GetSlotUtilizationAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default) =>
        ReadOperationsAsync<SlotUtilization>(StoredProcedure.Reports.GetSlotUtilization, shopId, fromDate, toDate, cancellationToken);

    private Task<IReadOnlyList<T>> ReadOperationsAsync<T>(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken) =>
        unitOfWork.WithConnectionAsync<IReadOnlyList<T>>(async (connection, transaction) => (await connection.QueryAsync<T>(new CommandDefinition(
            commandText: procedure,
            parameters: new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken))).AsList(), cancellationToken);

    private async Task<SalesSummary> GetSalesAsync(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var parameters = new DynamicParameters();
                parameters.Add("FromDate", fromDate);
                parameters.Add("ToDate", toDate);
                if (shopId.HasValue)
                    parameters.Add("ShopId", shopId.Value);

                var command = new CommandDefinition(
                    commandText: procedure,
                    parameters: parameters,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QuerySingleAsync<SalesSummary>(command));
            }, cancellationToken);
    }
}
