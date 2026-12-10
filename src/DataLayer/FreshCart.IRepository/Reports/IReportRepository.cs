using FreshCart.Common.Reports;

namespace FreshCart.IRepository.Reports;
public interface IReportRepository
{
    /// <summary>Reads scoped operational counts and timing averages for UTC creation cohorts.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<OperationalMetrics> GetOperationsAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads per-currency receipts and scoped completed refunds for the order cohort.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<OperationalMoney>> GetOperationsMoneyAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads up to 1001 slot reference-usage rows for the delivery-date range.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<SlotUtilization>> GetSlotUtilizationAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads platform sales totals for the requested date range.</summary>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads shop sales totals for the requested date range.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<SalesSummary> GetShopSalesAsync(Guid shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads popular shop products for the requested date range and result limit.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
