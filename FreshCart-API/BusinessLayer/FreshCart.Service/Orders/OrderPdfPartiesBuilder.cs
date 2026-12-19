using FreshCart.Common.Constants;
using MigraDoc.DocumentObjectModel;

namespace FreshCart.Service.Orders;
/// <summary>Builds the Billed to and Delivered to blocks from the purchaser and delivery address stored with the order.</summary>
internal static class OrderPdfPartiesBuilder
{
    /// <summary>Adds the two address blocks when the historical purchaser details were saved with the order.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    public static void Add(Section section, OrderPdfContext context)
    {
        var purchase = context.Purchase;
        var address = purchase.DeliveryAddress;
        if (!purchase.HistoricalDetailsAvailable || address is null)
            return;

        var table = OrderPdfBlocks.NewTable(section, 8.6, 0.6, 8.6);
        table.LeftPadding = 0;
        table.RightPadding = 0;
        var row = table.AddRow();
        AddHeading(row.Cells[0], context.Text(OrderDocumentMessages.BilledTo));
        AddHeading(row.Cells[2], context.Text(OrderDocumentMessages.DeliveredTo));
        var details = table.AddRow();
        details.Cells[0].Format.KeepWithNext = true;
        OrderPdfBlocks.Write(details.Cells[0], purchase.CustomerName ?? string.Empty, 10, true);
        if (!string.IsNullOrWhiteSpace(purchase.CustomerEmail))
            OrderPdfBlocks.Write(details.Cells[0], purchase.CustomerEmail, 9, false, OrderPdfTheme.Muted);
        if (!string.IsNullOrWhiteSpace(address.Phone))
            OrderPdfBlocks.Write(details.Cells[0], context.Text(OrderDocumentMessages.Phone) + ": " + address.Phone, 9, false, OrderPdfTheme.Muted);

        OrderPdfBlocks.Write(details.Cells[2], address.RecipientName, 10, true);
        OrderPdfBlocks.Write(details.Cells[2], address.AddressLine, 9);
        var state = GstStateNames.GetName(address.StateCode);
        OrderPdfBlocks.Write(details.Cells[2], string.Join(", ", new[] { address.City, state }.Where(part => !string.IsNullOrWhiteSpace(part))) + " " + address.PostalCode, 9);
        if (!string.IsNullOrWhiteSpace(address.Phone))
            OrderPdfBlocks.Write(details.Cells[2], context.Text(OrderDocumentMessages.Phone) + ": " + address.Phone, 9, false, OrderPdfTheme.Muted);
        if (!string.IsNullOrWhiteSpace(address.DeliveryInstructions))
            OrderPdfBlocks.Write(details.Cells[2], context.Text(OrderDocumentMessages.Instructions) + ": " + address.DeliveryInstructions, 8, false, OrderPdfTheme.Muted);

        OrderPdfBlocks.Space(section, 10);
    }

    /// <summary>Writes a small green caption with a rule under it.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="caption">The caption.</param>
    private static void AddHeading(MigraDoc.DocumentObjectModel.Tables.Cell cell, string caption)
    {
        var paragraph = OrderPdfBlocks.Write(cell, caption.ToUpperInvariant(), 7.5, true, OrderPdfTheme.Brand);
        paragraph.Format.Borders.Bottom.Width = 0.75;
        paragraph.Format.Borders.Bottom.Color = OrderPdfTheme.Line;
        paragraph.Format.SpaceAfter = 3;
        paragraph.Format.KeepWithNext = true;
    }
}
