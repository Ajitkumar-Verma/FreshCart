using Dapper;
using Microsoft.Extensions.DependencyInjection.Extensions;
using FreshCart.Common.Configuration;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auth;
using FreshCart.IRepository.Auditing;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Inventory;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Reviews;
using FreshCart.IRepository.Reports;
using FreshCart.IRepository.Notifications;
using FreshCart.IRepository.Shopping;
using FreshCart.Repository.Auth;
using FreshCart.Repository.Auditing;
using FreshCart.Repository.Catalog;
using FreshCart.Repository.Inventory;
using FreshCart.Repository.Marketplace;
using FreshCart.Repository.Orders;
using FreshCart.Repository.Reviews;
using FreshCart.Repository.Reports;
using FreshCart.Repository.Notifications;
using FreshCart.Repository.Shopping;
using FreshCart.Repository.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace FreshCart.Repository;
public static class DependencyInjection
{
    public static IServiceCollection AddFreshCartRepositories(this IServiceCollection services, string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException(ConfigurationErrorMessages.DatabaseConnectionMissing, nameof(connectionString));
        SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
        services.AddSingleton(new DatabaseOptions
        {
            FreshCart = connectionString
        });
        services.AddSingleton<IDbConnectionFactory, SqlServerConnectionFactory>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IIdGenerator, GuidIdGenerator>();
        // Repositories are stateless; every service method opens its own keyed unit of work.
        services.AddKeyedTransient<IUnitOfWork, UnitOfWork>(UnitOfWorkKeys.Operation);
        services.AddTransient<IProductRepository, ProductRepository>();
        services.AddTransient<IProductImageRepository, ProductImageRepository>();
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IShopRepository, ShopRepository>();
        services.AddTransient<IShopBranchRepository, ShopBranchRepository>();
        services.AddTransient<IShopMembershipRepository, ShopMembershipRepository>();
        services.AddTransient<IDeliveryConfigurationRepository, DeliveryConfigurationRepository>();
        services.AddTransient<IInventoryRepository, InventoryRepository>();
        services.AddTransient<FreshCart.IRepository.Tax.ITaxRepository, FreshCart.Repository.Tax.TaxRepository>();
        services.AddTransient<IPurchaseReliabilityRepository, PurchaseReliabilityRepository>();
        services.AddTransient<FreshCart.IRepository.Operations.IReadinessRepository, FreshCart.Repository.Operations.ReadinessRepository>();
        services.AddTransient<IShipmentTrackingRepository, ShipmentTrackingRepository>();
        services.AddTransient<IReturnRepository, ReturnRepository>();
        services.AddTransient<IOrderRepository, OrderRepository>();
        services.AddTransient<IOrderDocumentRepository, OrderDocumentRepository>();
        services.AddTransient<IOrderEmailRepository, OrderEmailRepository>();
        services.AddTransient<IDisputeRepository, DisputeRepository>();
        services.AddTransient<IRefundRepository, RefundRepository>();
        services.AddTransient<IReviewRepository, ReviewRepository>();
        services.AddTransient<INotificationRepository, NotificationRepository>();
        services.AddTransient<IAddressRepository, AddressRepository>();
        services.AddTransient<ICartRepository, CartRepository>();
        services.AddTransient<IWishlistRepository, WishlistRepository>();
        services.AddTransient<ILoyaltyRepository, LoyaltyRepository>();
        services.AddTransient<IProductAlertRepository, ProductAlertRepository>();
        services.AddTransient<IShoppingSuggestionRepository, ShoppingSuggestionRepository>();
        services.AddTransient<ICouponRepository, CouponRepository>();
        services.AddTransient<FreshCart.IRepository.Support.ISupportRepository, FreshCart.Repository.Support.SupportRepository>();
        services.AddTransient<IUserRepository, UserRepository>();
        services.AddTransient<FreshCart.IRepository.Operations.IListQueryRepository, FreshCart.Repository.Operations.ListQueryRepository>();
        services.AddTransient<IAccountSecurityRepository, AccountSecurityRepository>();
        services.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddTransient<IAuditLogRepository, AuditLogRepository>();
        services.AddTransient<IReportRepository, ReportRepository>();

        return services;
    }
}
