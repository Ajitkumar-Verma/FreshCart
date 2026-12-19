using Entities = FreshCart.Common.Entities;
using FreshCart.Service.Mapping;
using FreshCart.Common.Auth;
using FreshCart.IService.Auth;
using FreshCart.IService.Auditing;
using FreshCart.IService.Catalog;
using FreshCart.IService.Inventory;
using FreshCart.IService.Marketplace;
using FreshCart.IService.Orders;
using FreshCart.IService.Reviews;
using FreshCart.IService.Reports;
using FreshCart.IService.Notifications;
using FreshCart.IService.Shopping;
using FreshCart.Service.Auth;
using FreshCart.Service.Auditing;
using FreshCart.Service.Catalog;
using FreshCart.Service.Inventory;
using FreshCart.Service.Marketplace;
using FreshCart.Service.Orders;
using FreshCart.Service.Reviews;
using FreshCart.Service.Reports;
using FreshCart.Service.Notifications;
using FreshCart.Service.Shopping;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FreshCart.Service;
public static class DependencyInjection
{
    public static IServiceCollection AddFreshCartServices(this IServiceCollection services)
    {
        services.AddFreshCartMappings();
        services.TryAddSingleton(TimeProvider.System);
        services.AddTransient<FreshCart.Service.Common.ICoreServices, FreshCart.Service.Common.CoreServices>();
        services.AddHttpClient<IRazorpayGateway, RazorpayGateway>();
        services.AddScoped<IEmailSender, SmtpEmailSender>();
        services.AddScoped<IAccountEmailService, AccountEmailService>();
        // Services are stateless; each public method opens its own unit of work through ICoreServices.
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductImageService, ProductImageService>();
        services.AddScoped<IProductImageStorage, LocalProductImageStorage>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IShopService, ShopService>();
        services.AddScoped<IShopBranchService, ShopBranchService>();
        services.AddScoped<IShopMembershipService, ShopMembershipService>();
        services.AddScoped<IDeliveryConfigurationService, DeliveryConfigurationService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<FreshCart.IService.Tax.ITaxService, FreshCart.Service.Tax.TaxService>();
        services.AddScoped<IPaymentRecoveryService, PaymentRecoveryService>();
        services.AddHostedService<PaymentReconciliationWorker>();
        services.AddScoped<ICheckoutAttemptService, CheckoutAttemptService>();
        services.AddScoped<FreshCart.IService.Operations.IReadinessService, FreshCart.Service.Operations.ReadinessService>();
        services.AddScoped<IShipmentTrackingService, ShipmentTrackingService>();
        services.AddScoped<IReturnService, ReturnService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IDirectPurchaseService, DirectPurchaseService>();
        services.AddScoped<IOrderDocumentService, OrderDocumentService>();
        services.AddScoped<IOrderNotificationService, OrderNotificationService>();
        services.AddHostedService<OrderEmailWorker>();
        services.AddScoped<IDisputeService, DisputeService>();
        services.AddScoped<IRefundService, RefundService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<ILoyaltyService, LoyaltyService>();
        services.AddHostedService<LoyaltyWorker>();
        services.AddScoped<IProductAlertService, ProductAlertService>();
        services.AddScoped<IShoppingSuggestionService, ShoppingSuggestionService>();
        services.AddHostedService<ProductAlertWorker>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<FreshCart.IService.Support.ISupportService, FreshCart.Service.Support.SupportService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPasswordService, PasswordService>();
        services.AddScoped<FreshCart.IService.Operations.IListQueryService, FreshCart.Service.Operations.ListQueryService>();
        services.AddScoped<IAccountSecurityService, AccountSecurityService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IProfilePictureService, ProfilePictureService>();
        services.AddScoped<IAuditLogService, AuditLogService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher<Entities.Auth.UserAccount>, PasswordHasher<Entities.Auth.UserAccount>>();

        return services;
    }
}
