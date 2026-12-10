using FreshCart.Common.Reports;

namespace FreshCart.IRepository.Reports;

public interface IReportRepository
{
    /// <summary>Reads scoped operational counts and timing averages for UTC creation cohorts.</summary>
    Task<OperationalMetrics> GetOperationsAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads per-currency receipts and scoped completed refunds for the order cohort.</summary>
    Task<IReadOnlyList<OperationalMoney>> GetOperationsMoneyAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads up to 1001 slot reference-usage rows for the delivery-date range.</summary>
    Task<IReadOnlyList<SlotUtilization>> GetSlotUtilizationAsync(Guid? shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);


    /// <summary>Reads platform sales totals for the requested date range.</summary>
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads shop sales totals for the requested date range.</summary>
    Task<SalesSummary> GetShopSalesAsync(Guid shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads popular shop products for the requested date range and result limit.</summary>
    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
