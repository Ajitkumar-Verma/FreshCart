using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Reports;
/// <summary>Sales, product, stock and operations reports and their exports.</summary>
public interface IReportService
{
    /// <summary>Rechecks scope, generates sales/products/current-stock CSV and audits the server-produced export, returning it as a named CSV file.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="kind">Kind.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> ExportSummaryAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, string kind, DateTime fromDate, DateTime toDate);

    /// <summary>Checks platform or shop access and returns scoped operational metrics and explicitly defined cohorts.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reports.OperationsReport> GetOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate);

    /// <summary>Rechecks scope, generates formula-safe CSV and audits the export before returning it as a named CSV file.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> ExportOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate);

    /// <summary>Returns platform sales totals for the requested date range.</summary>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reports.SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate);

    /// <summary>Checks shop access and returns its sales totals for the date range.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Reports.SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate);

    /// <summary>Checks shop access and returns popular products within the requested limit.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="fromDate">From Date.</param>
    /// <param name="toDate">To Date.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Reports.PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take);
}
