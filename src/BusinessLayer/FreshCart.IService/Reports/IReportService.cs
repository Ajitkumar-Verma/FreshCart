using FreshCart.Common.Reports;

namespace FreshCart.IService.Reports;

public interface IReportService
{

    /// <summary>Returns platform sales totals for the requested date range.</summary>
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns its sales totals for the date range.</summary>
    Task<SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns popular products within the requested limit.</summary>
    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
