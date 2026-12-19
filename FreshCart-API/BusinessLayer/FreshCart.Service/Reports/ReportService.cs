using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Reports;
using FreshCart.IService.Reports;

namespace FreshCart.Service.Reports;
public sealed class ReportService(
    ICoreServices coreServices,
    IReportRepository reports,
    IShopRepository shops,
    FreshCart.IRepository.Auditing.IAuditLogRepository audit,
    FreshCart.IRepository.Inventory.IInventoryRepository inventory,
    IShopBranchRepository branches
)
    : ServiceBase(coreServices), IReportService
{
    public async Task<DTOs.Reports.SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Reports.SalesSummary, DTOs.Reports.SalesSummary>(await reports.GetPlatformSalesAsync(unitOfWork, fromDate, toDate));
    }

    public async Task<DTOs.Reports.SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageShopAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<Entities.Reports.SalesSummary, DTOs.Reports.SalesSummary>(await reports.GetShopSalesAsync(unitOfWork, shopId, fromDate, toDate));
    }

    public async Task<IReadOnlyList<DTOs.Reports.PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take)
    {
        ValidateRange(fromDate, toDate);
        Guard.ThrowIf<ValidationAppException>(take is < 1 or > 100, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageShopAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<IReadOnlyList<Entities.Reports.PopularProductReportItem>, IReadOnlyList<DTOs.Reports.PopularProductReportItem>>(await reports.GetPopularProductsAsync(unitOfWork, shopId, fromDate, toDate, take));
    }

    public async Task<DTOs.Files.FileContent> ExportSummaryAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, string kind, DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);
        Guard.ThrowIf<ValidationAppException>(kind is not (ReportExports.Sales or ReportExports.Products or ReportExports.Stock) || (!shopId.HasValue && kind != ReportExports.Sales), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            if (shopId.HasValue)
            {
                await EnsureCanManageShopAsync(unitOfWork, shopId.Value, actorUserId);
            }
            else
            {
                Guard.ThrowIfNot<ForbiddenAppException>(isPlatformAdmin, AppErrorCodes.Forbidden);
            }

            var name = shopId.HasValue ? (await shops.GetByIdAsync(unitOfWork, shopId.Value))?.Name ?? "Shop" : "Platform";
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
                    Clock.GetUtcNow().UtcDateTime.ToString("O")
                }
            };
            if (kind == ReportExports.Sales)
            {
                var sale = shopId.HasValue ? await reports.GetShopSalesAsync(unitOfWork, shopId.Value, fromDate, toDate) : await reports.GetPlatformSalesAsync(unitOfWork, fromDate, toDate);
                rows.Add(new object? [] { "Currency", "Orders", "Items", "Delivery", "Discounts", "Gross total" });
                rows.Add(new object? [] { sale.CurrencyCode ?? "Mixed / unspecified; no conversion", sale.OrderCount, sale.Subtotal, sale.DeliveryFees, sale.Discounts, sale.GrossTotal });
            }
            else if (kind == ReportExports.Products)
            {
                rows.Add(new object? [] { "Top products (up to 100)", "Unit", "Quantity", "Orders", "Sales total", "Currency" });
                foreach (var item in await reports.GetPopularProductsAsync(unitOfWork, shopId!.Value, fromDate, toDate, 100))
                {
                    rows.Add(new object? [] { item.ProductName, item.UnitName, item.QuantitySold, item.OrderCount, item.SalesTotal, item.CurrencyCode });
                }
            }
            else
            {
                rows.Add(new object? [] { "Current low stock snapshot; date filters do not apply", "Branch", "Product", "Pack", "Quantity", "Reorder threshold" });
                var branchNames = new Dictionary<Guid, string>();
                foreach (var item in await inventory.GetLowStockByShopAsync(unitOfWork, shopId!.Value))
                {
                    if (!branchNames.ContainsKey(item.ShopBranchId))
                    {
                        branchNames[item.ShopBranchId] = (await branches.GetByIdAsync(unitOfWork, shopId.Value, item.ShopBranchId))?.Name ?? "Dispatch branch";
                    }

                    rows.Add(new object? [] { "Stock", branchNames[item.ShopBranchId], item.ProductName, item.VariantName, item.QuantityOnHand, item.ReorderLevel });
                }
            }

            var content = ReportCsv.Render(rows);

            await audit.CreateAsync(unitOfWork, actorUserId, "Export " + kind + " report", "Report", shopId?.ToString() ?? "Platform", $"UTC {fromDate:yyyy-MM-dd} through {toDate:yyyy-MM-dd}; data rows {rows.Count - 2}.");

            await unitOfWork.Save();

            return new DTOs.Files.FileContent
            {
                FileName = $"freshcart-{kind}-{fromDate:yyyy-MM-dd}-{toDate:yyyy-MM-dd}.csv",
                ContentType = ReportExports.CsvContentType,
                Content = content
            };
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Reports.OperationsReport> GetOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Reports.OperationsReport, DTOs.Reports.OperationsReport>(await BuildOperationsReportAsync(unitOfWork, shopId, actorUserId, isPlatformAdmin, fromDate, toDate));
    }

    public async Task<DTOs.Files.FileContent> ExportOperationsAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate)
    {
        ValidateRange(fromDate, toDate);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var report = await BuildOperationsReportAsync(unitOfWork, shopId, actorUserId, isPlatformAdmin, fromDate, toDate);
            var content = OperationsCsv.Render(report);

            await audit.CreateAsync(unitOfWork, actorUserId, "Export operational report", "OperationsReport", shopId?.ToString() ?? "Platform", $"UTC {fromDate:yyyy-MM-dd} through {toDate:yyyy-MM-dd}; slot rows {report.Slots.Count}; truncated {report.SlotsTruncated}.");

            await unitOfWork.Save();

            return new DTOs.Files.FileContent
            {
                FileName = $"freshcart-operations-{fromDate:yyyy-MM-dd}-{toDate:yyyy-MM-dd}.csv",
                ContentType = ReportExports.CsvContentType,
                Content = content
            };
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Builds the operations report inside the caller's unit of work after checking access.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop to report on, or null for the platform.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <param name="isPlatformAdmin">Whether the actor is a platform administrator.</param>
    /// <param name="fromDate">The first day, inclusive.</param>
    /// <param name="toDate">The last day, inclusive.</param>
    /// <returns>The operations report.</returns>
    private async Task<Entities.Reports.OperationsReport> BuildOperationsReportAsync(IUnitOfWork unitOfWork, Guid? shopId, Guid actorUserId, bool isPlatformAdmin, DateTime fromDate, DateTime toDate)
    {
        if (shopId.HasValue)
        {
            await EnsureCanManageShopAsync(unitOfWork, shopId.Value, actorUserId);
        }
        else
        {
            Guard.ThrowIfNot<ForbiddenAppException>(isPlatformAdmin, AppErrorCodes.Forbidden);
        }

        var metrics = await reports.GetOperationsAsync(unitOfWork, shopId, fromDate, toDate);

        var amounts = await reports.GetOperationsMoneyAsync(unitOfWork, shopId, fromDate, toDate);

        var slots = await reports.GetSlotUtilizationAsync(unitOfWork, shopId, fromDate, toDate);
        foreach (var slot in slots)
        {
            slot.ReferenceUsagePercent = slot.ReferenceCapacity > 0 ? decimal.Round(slot.Bookings * 100m / slot.ReferenceCapacity, 2) : 0;
        }

        return new Entities.Reports.OperationsReport
        {
            FromDate = fromDate.Date,
            ToDate = toDate.Date,
            GeneratedAtUtc = Clock.GetUtcNow().UtcDateTime,
            PlatformScope = !shopId.HasValue,
            Metrics = metrics,
            Money = amounts,
            Slots = slots.Take(ReportExports.MaximumSlotRows).ToArray(),
            SlotsTruncated = slots.Count > ReportExports.MaximumSlotRows
        };
    }

    /// <summary>Requires that the actor can manage the shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being reported on.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureCanManageShopAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Checks the report date range rules.</summary>
    /// <param name="fromDate">The first day, inclusive.</param>
    /// <param name="toDate">The last day, inclusive.</param>
    private static void ValidateRange(DateTime fromDate, DateTime toDate)
    {
        Guard.ThrowIf<ValidationAppException>(fromDate == default || toDate == default || fromDate.Year < 1753 || toDate.Date == DateTime.MaxValue.Date || fromDate.Date > toDate.Date || (toDate.Date - fromDate.Date).TotalDays > 366, AppErrorCodes.Validation);
    }
}
