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
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.ReportsGetPopularProducts,
            parameters: new
            {
                ShopId = shopId,
                FromDate = fromDate,
                ToDate = toDate,
                Take = take
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Reports.PopularProductReportItem>(command)).AsList();
    }

    public async Task<Entities.Reports.OperationalMetrics> GetOperationsAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleAsync<Entities.Reports.OperationalMetrics>(new CommandDefinition(
            commandText: StoredProcedure.ReportsGetOperations,
            parameters: new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public Task<IReadOnlyList<Entities.Reports.OperationalMoney>> GetOperationsMoneyAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return ReadOperationsAsync<Entities.Reports.OperationalMoney>(StoredProcedure.ReportsGetOperationsMoney, shopId, fromDate, toDate, cancellationToken);
    }

    public Task<IReadOnlyList<Entities.Reports.SlotUtilization>> GetSlotUtilizationAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        return ReadOperationsAsync<Entities.Reports.SlotUtilization>(StoredProcedure.ReportsGetSlotUtilization, shopId, fromDate, toDate, cancellationToken);
    }

    private async Task<IReadOnlyList<T>> ReadOperationsAsync<T>(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<T>(new CommandDefinition(
            commandText: procedure,
            parameters: new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    private async Task<Entities.Reports.SalesSummary> GetSalesAsync(string procedure, Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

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
            cancellationToken: cancellationToken
        );

        return (await connection.QuerySingleAsync<Entities.Reports.SalesSummary>(command));
    }
}
