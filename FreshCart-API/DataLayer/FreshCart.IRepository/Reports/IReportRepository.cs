using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Reports;
public interface IReportRepository
{
    /// <summary>Reads scoped operational counts and timing averages for UTC creation cohorts.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.OperationalMetrics> GetOperationsAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate);

    /// <summary>Reads per-currency receipts and scoped completed refunds for the order cohort.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reports.OperationalMoney>> GetOperationsMoneyAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate);

    /// <summary>Reads up to 1001 slot reference-usage rows for the delivery-date range.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reports.SlotUtilization>> GetSlotUtilizationAsync(IUnitOfWork unitOfWork, Guid? shopId, DateTime fromDate, DateTime toDate);

    /// <summary>Reads platform sales totals for the requested date range.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.SalesSummary> GetPlatformSalesAsync(IUnitOfWork unitOfWork, DateTime fromDate, DateTime toDate);

    /// <summary>Reads shop sales totals for the requested date range.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.SalesSummary> GetShopSalesAsync(IUnitOfWork unitOfWork, Guid shopId, DateTime fromDate, DateTime toDate);

    /// <summary>Reads popular shop products for the requested date range and result limit.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reports.PopularProductReportItem>> GetPopularProductsAsync(IUnitOfWork unitOfWork, Guid shopId, DateTime fromDate, DateTime toDate, int take);
}
