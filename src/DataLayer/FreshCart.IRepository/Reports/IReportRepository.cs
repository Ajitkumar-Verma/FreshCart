using FreshCart.Common.Reports;

namespace FreshCart.IRepository.Reports;

public interface IReportRepository
{

    /// <summary>Reads platform sales totals for the requested date range.</summary>
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads shop sales totals for the requested date range.</summary>
    Task<SalesSummary> GetShopSalesAsync(Guid shopId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Reads popular shop products for the requested date range and result limit.</summary>
    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
