namespace FreshCart.Common.Orders;

public sealed record CheckoutQuote(
    decimal Subtotal,
    decimal DeliveryFee,
    decimal DiscountAmount,
    decimal GrandTotal,
    string CurrencyCode);

