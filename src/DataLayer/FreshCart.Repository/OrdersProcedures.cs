namespace FreshCart.Repository;
public static class OrdersProcedures
{
    public const string Search = "dbo.Order_Search";
    public const string GetByUser = "dbo.Order_GetByUser";
    public const string GetById = "dbo.Order_GetById";
    public const string GetShopOrders = "dbo.Order_GetShopOrders";
    public const string GetShopOrdersByOrderId = "dbo.Order_GetShopOrdersByOrderId";
    public const string GetItemsByShopOrderId = "dbo.OrderItem_GetByShopOrderId";
    public const string GetStockLinesByOrderId = "dbo.Order_GetStockLinesByOrderId";
    public const string GetStockLinesByShopOrderId = "dbo.Order_GetStockLinesByShopOrderId";
    public const string Create = "dbo.Order_Create";
    public const string CreateShopOrder = "dbo.ShopOrder_Create";
    public const string CreateItem = "dbo.OrderItem_Create";
    public const string CreatePayment = "dbo.Payment_Create";
    public const string GetPaymentByOrderId = "dbo.Payment_GetByOrderId";
    public const string ConfirmCashPayment = "dbo.Payment_ConfirmCash";
    public const string ConfirmRazorpayPayment = "dbo.Payment_ConfirmRazorpay";
    public const string CreateCouponUsage = "dbo.CouponUsage_Create";
    public const string GetShopId = "dbo.ShopOrder_GetShopId";
    public const string UpdateShopStatus = "dbo.ShopOrder_UpdateStatus";
    public const string SetOrderStatus = "dbo.Order_SetStatus";
    public const string SetPaymentStatus = "dbo.Payment_SetStatus";
    public const string SetOrderPaymentStatus = "dbo.Order_SetPaymentStatus";
    public const string AddStatusHistory = "dbo.OrderStatusHistory_Create";
}
