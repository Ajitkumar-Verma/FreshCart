using FreshCart.Common.Reports;

namespace FreshCart.IService.Reports;

public interface IReportService
{
    /// <summary>Rechecks scope, generates sales/products/current-stock CSV and audits the server-produced export.</summary>
    Task<byte[]> ExportSummaryAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, string kind, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks platform or shop access and returns scoped operational metrics and explicitly defined cohorts.</summary>
    Task<OperationsReport> GetOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Rechecks scope, generates formula-safe CSV and audits the export before returning its bytes.</summary>
    Task<byte[]> ExportOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);


    /// <summary>Returns platform sales totals for the requested date range.</summary>
    Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns its sales totals for the date range.</summary>
    Task<SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns popular products within the requested limit.</summary>
    Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
