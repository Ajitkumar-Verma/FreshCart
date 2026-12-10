using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Reports;
public interface IReportService
{
    /// <summary>Rechecks scope, generates sales/products/current-stock CSV and audits the server-produced export.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="kind">Kind.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<byte[]> ExportSummaryAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, string kind, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks platform or shop access and returns scoped operational metrics and explicitly defined cohorts.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.OperationsReport> GetOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Rechecks scope, generates formula-safe CSV and audits the export before returning its bytes.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<byte[]> ExportOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Returns platform sales totals for the requested date range.</summary>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns its sales totals for the date range.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Reports.SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default);

    /// <summary>Checks shop access and returns popular products within the requested limit.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Reports.PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default);
}
