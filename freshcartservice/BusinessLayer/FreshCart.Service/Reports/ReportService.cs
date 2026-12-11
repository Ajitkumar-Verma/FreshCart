using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Reports;
using FreshCart.IService.Reports;

namespace FreshCart.Service.Reports;
public sealed class ReportService(
    IReportRepository reports,
    IShopRepository shops,
    FreshCart.IRepository.Auditing.IAuditLogRepository audit,
    IUnitOfWork unitOfWork,
    FreshCart.IRepository.Inventory.IInventoryRepository inventory,
    IShopBranchRepository branches,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IReportService
{
    public async Task<Entities.Reports.SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        ValidateRange(fromDate, toDate);

        return await reports.GetPlatformSalesAsync(fromDate, toDate, cancellationToken);
    }

    public async Task<Entities.Reports.SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        ValidateRange(fromDate, toDate);
        await EnsureCanManageShopAsync(shopId, actorUserId, cancellationToken);

        return await reports.GetShopSalesAsync(shopId, fromDate, toDate, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Reports.PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        ValidateRange(fromDate, toDate);
        if (take is < 1 or > 100)
            throw new ValidationAppException();
        await EnsureCanManageShopAsync(shopId, actorUserId, cancellationToken);

        return await reports.GetPopularProductsAsync(shopId, fromDate, toDate, take, cancellationToken);
    }

    public async Task<byte[]> ExportSummaryAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, string kind, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        ValidateRange(fromDate, toDate);
        if (kind is not (ReportExports.Sales or ReportExports.Products or ReportExports.Stock) || (!shopId.HasValue && kind != ReportExports.Sales))
            throw new ValidationAppException();
        if (shopId.HasValue)
            await EnsureCanManageShopAsync(shopId.Value, actorUserId, cancellationToken);
        else if (!isPlatformAdmin)
            throw new ForbiddenAppException();
        var name = shopId.HasValue ? (await shops.GetByIdAsync(shopId.Value, cancellationToken))?.Name ?? "Shop" : "Platform";
        var rows = new List<object? []>
        {
            new object? []
            {
                "Scope",
                name,
                "From UTC inclusive",
                fromDate.ToString("yyyy-MM-dd"),
                "To UTC inclusive",
                toDate.ToString("yyyy-MM-dd"),
                "Generated UTC",
                DateTime.UtcNow.ToString("O")
            }
        };
        if (kind == ReportExports.Sales)
        {
            var sale = shopId.HasValue ? await reports.GetShopSalesAsync(shopId.Value, fromDate, toDate, cancellationToken) : await reports.GetPlatformSalesAsync(fromDate, toDate, cancellationToken);
            rows.Add(new object? [] { "Currency", "Orders", "Items", "Delivery", "Discounts", "Gross total" });
            rows.Add(new object? [] { sale.CurrencyCode ?? "Mixed / unspecified; no conversion", sale.OrderCount, sale.Subtotal, sale.DeliveryFees, sale.Discounts, sale.GrossTotal });
        }
        else if (kind == ReportExports.Products)
        {
            rows.Add(new object? [] { "Top products (up to 100)", "Unit", "Quantity", "Orders", "Sales total", "Currency" });
            foreach (var item in await reports.GetPopularProductsAsync(shopId!.Value, fromDate, toDate, 100, cancellationToken))
                rows.Add(new object? [] { item.ProductName, item.UnitName, item.QuantitySold, item.OrderCount, item.SalesTotal, item.CurrencyCode });
        }
        else
        {
            rows.Add(new object? [] { "Current low stock snapshot; date filters do not apply", "Branch", "Product", "Pack", "Quantity", "Reorder threshold" });
            var branchNames = new Dictionary<Guid, string>();
            foreach (var item in await inventory.GetLowStockByShopAsync(shopId!.Value, cancellationToken))
            {
                if (!branchNames.ContainsKey(item.ShopBranchId))
                    branchNames[item.ShopBranchId] = (await branches.GetByIdAsync(shopId.Value, item.ShopBranchId, cancellationToken))?.Name ?? "Dispatch branch";
                rows.Add(new object? [] { "Stock", branchNames[item.ShopBranchId], item.ProductName, item.VariantName, item.QuantityOnHand, item.ReorderLevel });
            }
        }

        var content = ReportCsv.Render(rows);
        await audit.CreateAsync(actorUserId, "Export " + kind + " report", "Report", shopId?.ToString() ?? "Platform", $"UTC {fromDate:yyyy-MM-dd} through {toDate:yyyy-MM-dd}; data rows {rows.Count - 2}.", cancellationToken);

        return content;
    }

    public async Task<Entities.Reports.OperationsReport> GetOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        ValidateRange(fromDate, toDate);
        if (shopId.HasValue)
            await EnsureCanManageShopAsync(shopId.Value, actorUserId, cancellationToken);
        else if (!isPlatformAdmin)
            throw new ForbiddenAppException();
        await UnitOfWork.BeginAsync(System.Data.IsolationLevel.Serializable, cancellationToken);
        try
        {
            var metrics = await reports.GetOperationsAsync(shopId, fromDate, toDate, cancellationToken);

            var amounts = await reports.GetOperationsMoneyAsync(shopId, fromDate, toDate, cancellationToken);

            var slots = await reports.GetSlotUtilizationAsync(shopId, fromDate, toDate, cancellationToken);
            foreach (var slot in slots)
                slot.ReferenceUsagePercent = slot.ReferenceCapacity > 0 ? decimal.Round(slot.Bookings * 100m / slot.ReferenceCapacity, 2) : 0;
            await UnitOfWork.Save(cancellationToken);

            return new Entities.Reports.OperationsReport
            {
                FromDate = fromDate.Date,
                ToDate = toDate.Date,
                GeneratedAtUtc = DateTime.UtcNow,
                PlatformScope = !shopId.HasValue,
                Metrics = metrics,
                Money = amounts,
                Slots = slots.Take(ReportExports.MaximumSlotRows).ToArray(),
                SlotsTruncated = slots.Count > ReportExports.MaximumSlotRows
            };
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<byte[]> ExportOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var report = await GetOperationsAsync(shopId, actorUserId, isPlatformAdmin, fromDate, toDate, cancellationToken);
        var content = OperationsCsv.Render(report);
        await audit.CreateAsync(actorUserId, "Export operational report", "OperationsReport", shopId?.ToString() ?? "Platform", $"UTC {fromDate:yyyy-MM-dd} through {toDate:yyyy-MM-dd}; slot rows {report.Slots.Count}; truncated {report.SlotsTruncated}.", cancellationToken);

        return content;
    }

    private async Task EnsureCanManageShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static void ValidateRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate == default || toDate == default || fromDate.Year < 1753 || toDate.Date == DateTime.MaxValue.Date || fromDate.Date > toDate.Date || (toDate.Date - fromDate.Date).TotalDays > 366)
            throw new ValidationAppException();
    }
}
