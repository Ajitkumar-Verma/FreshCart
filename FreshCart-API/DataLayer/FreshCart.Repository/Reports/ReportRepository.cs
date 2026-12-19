using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Reports;

namespace FreshCart.Repository.Reports;
public sealed class ReportRepository : IReportRepository
{
    public Task<Entities.Reports.SalesSummary> GetPlatformSalesAsync(IUnitOfWork unitOfWork, DateTime fromDate, DateTime toDate)
    {
        return GetSalesAsync(unitOfWork, StoredProcedures.ReportsGetPlatformSales, null, fromDate, toDate);
    }

    public Task<Entities.Reports.SalesSummary> GetShopSalesAsync(IUnitOfWork unitOfWork, Guid shopId, DateTime fromDate, DateTime toDate)
    {
        return GetSalesAsync(unitOfWork, StoredProcedures.ReportsGetShopSales, shopId, fromDate, toDate);
    }

    public async Task<IReadOnlyList<Entities.Reports.PopularProductReportItem>> GetPopularProductsAsync(IUnitOfWork unitOfWork, Guid shopId, DateTime fromDate, DateTime toDate, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Reports.PopularProductReportItem>(
            StoredProcedures.ReportsGetPopularProducts,
            new
            {
                ShopId = shopId,
                FromDate = fromDate,
                ToDate = toDate,
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Reports.OperationalMetrics> GetOperationsAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate)
    {
        return await unitOfWork.Connection.QuerySingleAsync<Entities.Reports.OperationalMetrics>(
            StoredProcedures.ReportsGetOperations,
            new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<IReadOnlyList<Entities.Reports.OperationalMoney>> GetOperationsMoneyAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate)
    {
        return ReadOperationsAsync<Entities.Reports.OperationalMoney>(unitOfWork, StoredProcedures.ReportsGetOperationsMoney, shopId, fromDate, toDate);
    }

    public Task<IReadOnlyList<Entities.Reports.SlotUtilization>> GetSlotUtilizationAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate)
    {
        return ReadOperationsAsync<Entities.Reports.SlotUtilization>(unitOfWork, StoredProcedures.ReportsGetSlotUtilization, shopId, fromDate, toDate);
    }

    private static async Task<IReadOnlyList<T>> ReadOperationsAsync<T>(IUnitOfWork unitOfWork, string procedure, Guid? shopId, DateTime fromDate, DateTime toDate)
    {
        return (await unitOfWork.Connection.QueryAsync<T>(
            procedure,
            new
            {
                ShopId = shopId,
                FromDate = fromDate.Date,
                ToDate = toDate.Date
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    private static async Task<Entities.Reports.SalesSummary> GetSalesAsync(IUnitOfWork unitOfWork, string procedure, Guid? shopId, DateTime fromDate, DateTime toDate)
    {
        var parameters = new DynamicParameters();
        parameters.Add("FromDate", fromDate);
        parameters.Add("ToDate", toDate);
        if (shopId.HasValue)
        {
            parameters.Add("ShopId", shopId.Value);
        }

        return await unitOfWork.Connection.QuerySingleAsync<Entities.Reports.SalesSummary>(
            procedure,
            parameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
