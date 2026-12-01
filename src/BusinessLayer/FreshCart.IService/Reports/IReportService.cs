using FreshCart.Common.Reports;

namespace FreshCart.IService.Reports;

public interface IReportService
{
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    Task<SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
