using FreshCart.Common.Exceptions;
using FreshCart.Common.Reports;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Reports;
using FreshCart.IService.Reports;

namespace FreshCart.Service.Reports;

public sealed class ReportService(IReportRepository reports, IShopRepository shops) : IReportService
{
    public Task<SalesSummary> GetPlatformSalesAsync(DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        ValidateRange(fromDate, toDate);
        return reports.GetPlatformSalesAsync(fromDate, toDate, cancellationToken);
    }

    public async Task<SalesSummary> GetShopSalesAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, CancellationToken cancellationToken = default)
    {
        ValidateRange(fromDate, toDate);
        await EnsureCanManageShopAsync(shopId, actorUserId, cancellationToken);
        return await reports.GetShopSalesAsync(shopId, fromDate, toDate, cancellationToken);
    }

    public async Task<IReadOnlyList<PopularProductReportItem>> GetPopularProductsAsync(Guid shopId, Guid actorUserId, DateTime fromDate, DateTime toDate, int take, CancellationToken cancellationToken = default)
    {
        ValidateRange(fromDate, toDate);
        if (take is < 1 or > 100)
            throw new ValidationAppException();
        await EnsureCanManageShopAsync(shopId, actorUserId, cancellationToken);
        return await reports.GetPopularProductsAsync(shopId, fromDate, toDate, take, cancellationToken);
    }

    private async Task EnsureCanManageShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static void ValidateRange(DateTime fromDate, DateTime toDate)
    {
        if (fromDate == default || toDate == default || fromDate.Date > toDate.Date || (toDate.Date - fromDate.Date).TotalDays > 366)
            throw new ValidationAppException();
    }
}
