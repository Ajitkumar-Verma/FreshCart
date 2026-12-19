using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Localization;
using System.Globalization;

namespace FreshCart.Service.Orders;
/// <summary>Holds the stored order document and the text, money and date helpers every invoice section builder uses.</summary>
internal sealed class OrderPdfContext
{
    private const string RupeeCode = "INR";
    private const string RupeeSymbol = "₹";
    private readonly IErrorLocalizer _localizer;

    public OrderPdfContext(Entities.Orders.OrderDocument purchase, IErrorLocalizer localizer, DateTime generatedAtUtc)
    {
        Purchase = purchase;
        GeneratedAtUtc = generatedAtUtc;
        _localizer = localizer;
    }

    public Entities.Orders.OrderDocument Purchase { get; }

    public DateTime GeneratedAtUtc { get; }

    public string Currency
    {
        get { return Purchase.Totals.CurrencyCode; }
    }

    public bool IsRupee
    {
        get { return string.Equals(Currency, RupeeCode, StringComparison.OrdinalIgnoreCase); }
    }

    /// <summary>Gets a value indicating whether at least one shop order recorded a seller GSTIN, which makes the document a GST tax invoice.</summary>
    public bool IsTaxInvoice
    {
        get { return Purchase.Shipments.Any(shipment => !string.IsNullOrWhiteSpace(shipment.Tax?.Gstin)); }
    }

    /// <summary>Formats a date as 12 Dec 2026.</summary>
    /// <param name="value">The date.</param>
    /// <returns>The text.</returns>
    public static string Date(DateTime value)
    {
        return value.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
    }

    /// <summary>Formats a delivery slot as 09:00 - 11:00.</summary>
    /// <param name="startsAt">Slot start.</param>
    /// <param name="endsAt">Slot end.</param>
    /// <returns>The text, or an empty string when the start is missing.</returns>
    public static string Slot(TimeSpan? startsAt, TimeSpan? endsAt)
    {
        if (!startsAt.HasValue)
            return string.Empty;

        var start = startsAt.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture);

        return endsAt.HasValue ? $"{start} - {endsAt.Value.ToString(@"hh\:mm", CultureInfo.InvariantCulture)}" : start;
    }

    /// <summary>Gets the localized text for a message key and formats it with the arguments.</summary>
    /// <param name="key">The message key.</param>
    /// <param name="arguments">The format arguments.</param>
    /// <returns>The text.</returns>
    public string Text(string key, params object?[] arguments)
    {
        var template = _localizer.GetMessage(key);

        return arguments.Length == 0 ? template : string.Format(CultureInfo.InvariantCulture, template, arguments);
    }

    /// <summary>Formats an amount with the currency symbol, for example ₹1,234.50.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public string Money(decimal amount)
    {
        var number = OrderPdfFormat.Number(Math.Abs(amount), IsRupee);
        var sign = amount < 0 ? "-" : string.Empty;

        return IsRupee ? sign + RupeeSymbol + number : $"{sign}{Currency} {number}";
    }

    /// <summary>Formats an amount without the currency symbol, for table cells whose header names the currency.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public string Number(decimal amount)
    {
        return OrderPdfFormat.Number(amount, IsRupee);
    }

    /// <summary>Gets the localized order status name.</summary>
    /// <param name="status">The order status code.</param>
    /// <returns>The name.</returns>
    public string OrderStatus(byte status)
    {
        return _localizer.GetMessage(OrderStatusNames.GetResourceKey(status));
    }

    /// <summary>Gets the localized payment status name.</summary>
    /// <param name="status">The payment status code.</param>
    /// <returns>The name.</returns>
    public string PaymentStatus(byte status)
    {
        return _localizer.GetMessage(OrderStatusNames.PaymentResourceKey(status));
    }
}
