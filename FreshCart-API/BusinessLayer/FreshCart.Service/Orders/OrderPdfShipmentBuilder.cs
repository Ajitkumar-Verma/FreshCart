using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

namespace FreshCart.Service.Orders;
/// <summary>Builds the per-shop section: seller block, line-item table, GST summary and shop total.</summary>
internal static class OrderPdfShipmentBuilder
{
    private const string Dash = "-";

    /// <summary>Adds the section of one shop order.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    /// <param name="shipment">The shop order of the stored document.</param>
    /// <param name="number">The one-based position of the shop order.</param>
    public static void Add(Section section, OrderPdfContext context, Entities.Orders.OrderShipmentDocument shipment, int number)
    {
        AddItems(section, context, shipment, number);
        AddGstSummary(section, context, shipment);
        if (shipment.Status == OrderStatuses.Cancelled)
            OrderPdfBlocks.Notice(section, context.Text(OrderDocumentMessages.ShopCancelledNote), OrderPdfTheme.Danger, OrderPdfTheme.DangerSoft);

        OrderPdfBlocks.Space(section, 10);
    }

    /// <summary>Adds the dark green bar with the shop name and its status as the first heading row.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="shipment">The shop order.</param>
    /// <param name="number">The one-based position of the shop order.</param>
    private static void AddHeading(Table table, OrderPdfContext context, Entities.Orders.OrderShipmentDocument shipment, int number)
    {
        var row = table.AddRow();
        row.HeadingFormat = true;
        row.Shading.Color = OrderPdfTheme.BrandDark;
        row.Cells[0].MergeRight = table.Columns.Count - 1;
        var name = shipment.ShopName ?? context.Text(OrderDocumentMessages.Shop, number);
        var paragraph = row.Cells[0].AddParagraph();
        OrderPdfBlocks.Style(paragraph, 10, true, Colors.White, ParagraphAlignment.Left);
        paragraph.Format.TabStops.AddTabStop(Unit.FromCentimeter(OrderPdfTheme.ContentWidthCentimeters - 0.3), TabAlignment.Right);
        paragraph.Format.SpaceBefore = 2;
        paragraph.Format.SpaceAfter = 2;
        var label = paragraph.AddFormattedText(context.Text(OrderDocumentMessages.SoldBy).ToUpperInvariant() + "   ");
        label.Size = 7;
        label.Bold = false;
        paragraph.AddText(name);
        var status = paragraph.AddFormattedText("\t" + context.OrderStatus(shipment.Status));
        status.Size = 8.5;
    }

    /// <summary>Adds the dispatch branch, delivery slot and, when recorded, the seller GSTIN, state and place of supply as the second heading row.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="shipment">The shop order.</param>
    private static void AddSellerDetails(Table table, OrderPdfContext context, Entities.Orders.OrderShipmentDocument shipment)
    {
        var row = table.AddRow();
        row.HeadingFormat = true;
        row.Shading.Color = OrderPdfTheme.BrandSoft;
        row.Cells[0].MergeRight = table.Columns.Count - 1;
        var tax = shipment.Tax;
        var cell = row.Cells[0];
        if (!string.IsNullOrWhiteSpace(shipment.BranchName))
            AddDetail(cell, context.Text(OrderDocumentMessages.Dispatch), string.Join(", ", new[] { shipment.BranchName, shipment.DispatchAddress }.Where(part => !string.IsNullOrWhiteSpace(part))));

        if (shipment.DeliveryDate.HasValue)
        {
            var slot = OrderPdfContext.Slot(shipment.StartsAt, shipment.EndsAt);
            var date = OrderPdfContext.Date(shipment.DeliveryDate.Value.ToDateTime(TimeOnly.MinValue));
            AddDetail(cell, context.Text(OrderDocumentMessages.DeliveryOn), string.IsNullOrEmpty(slot) ? date : $"{date}, {slot}");
        }

        var facts = new List<(string Label, string Value)>();
        if (!string.IsNullOrWhiteSpace(tax?.Gstin))
            facts.Add((context.Text(OrderDocumentMessages.Gstin), tax.Gstin));
        if (!string.IsNullOrWhiteSpace(tax?.SellerStateCode))
            facts.Add((context.Text(OrderDocumentMessages.SellerState), StateText(tax.SellerStateName, tax.SellerStateCode)));
        if (!string.IsNullOrWhiteSpace(tax?.SupplyStateCode))
            facts.Add((context.Text(OrderDocumentMessages.PlaceOfSupply), StateText(tax.SupplyStateName, tax.SupplyStateCode)));
        if (facts.Count > 0)
            AddDetails(cell, facts);
    }

    /// <summary>Adds the line-item table, the delivery charge row and, for orders with several shops, the shop total.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    /// <param name="shipment">The shop order.</param>
    /// <param name="number">The one-based position of the shop order.</param>
    private static void AddItems(Section section, OrderPdfContext context, Entities.Orders.OrderShipmentDocument shipment, int number)
    {
        var tax = shipment.Tax;
        var withTax = tax is not null;
        var withDiscount = withTax && tax!.Items.Any(line => line.DiscountAmount > 0);
        var currency = context.IsRupee ? "(₹)" : "(" + context.Currency + ")";
        var columns = new List<(string Header, double Width, ParagraphAlignment Align)>
        {
            (context.Text(OrderDocumentMessages.ColNumber), 0.7, ParagraphAlignment.Left),
            (context.Text(OrderDocumentMessages.ColItem), 0, ParagraphAlignment.Left),
            (context.Text(OrderDocumentMessages.ColQuantity), withTax ? 1.2 : 1.6, ParagraphAlignment.Right),
            (context.Text(OrderDocumentMessages.ColRate) + " " + currency, withTax ? 1.8 : 2.6, ParagraphAlignment.Right)
        };
        if (withDiscount)
        {
            columns.Add((context.Text(OrderDocumentMessages.ColAmount) + " " + currency, 1.9, ParagraphAlignment.Right));
            columns.Add((context.Text(OrderDocumentMessages.ColDiscount), 1.6, ParagraphAlignment.Right));
        }

        if (withTax)
        {
            columns.Add((context.Text(OrderDocumentMessages.ColTaxable) + " " + currency, withDiscount ? 2.0 : 2.3, ParagraphAlignment.Right));
            columns.Add((context.Text(OrderDocumentMessages.ColGstRate), 1.1, ParagraphAlignment.Right));
            columns.Add((context.Text(OrderDocumentMessages.ColGst), withDiscount ? 1.6 : 1.8, ParagraphAlignment.Right));
            columns.Add((context.Text(OrderDocumentMessages.ColTotal) + " " + currency, withDiscount ? 2.0 : 2.3, ParagraphAlignment.Right));
        }
        else
        {
            columns.Add((context.Text(OrderDocumentMessages.ColAmount) + " " + currency, 3.0, ParagraphAlignment.Right));
        }

        var fixedWidth = columns.Sum(column => column.Width);
        var widths = columns.Select(column => column.Width > 0 ? column.Width : OrderPdfTheme.ContentWidthCentimeters - fixedWidth).ToArray();
        var table = OrderPdfBlocks.NewTable(section, widths);
        table.TopPadding = 3.5;
        table.BottomPadding = 3.5;
        table.LeftPadding = 4;
        table.RightPadding = 4;
        table.Borders.Bottom.Width = 0.5;
        table.Borders.Bottom.Color = OrderPdfTheme.Line;
        AddHeading(table, context, shipment, number);
        AddSellerDetails(table, context, shipment);
        var header = table.AddRow();
        header.HeadingFormat = true;
        header.Shading.Color = OrderPdfTheme.Zebra;
        header.VerticalAlignment = VerticalAlignment.Bottom;
        for (var index = 0; index < columns.Count; index++)
            OrderPdfBlocks.Write(header.Cells[index], columns[index].Header, 7, true, OrderPdfTheme.BrandDark, columns[index].Align);

        var used = new HashSet<Entities.Tax.OrderTaxLine>();
        var position = 0;
        foreach (var item in shipment.Items)
        {
            var line = FindTaxLine(tax, item, position, used);
            AddItemRow(table, context, columns, item, line, ++position, withDiscount);
        }

        if (shipment.DeliveryFee > 0)
            AddDeliveryRow(table, context, columns, shipment, tax?.Delivery, ++position, withDiscount);

        if (context.Purchase.Shipments.Count > 1)
            AddShopTotalRows(table, context, columns.Count, shipment, withTax);
    }

    /// <summary>Adds the GST summary table of the shop: taxable value and tax per rate, with CGST, SGST, UTGST or IGST as recorded.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    /// <param name="shipment">The shop order.</param>
    private static void AddGstSummary(Section section, OrderPdfContext context, Entities.Orders.OrderShipmentDocument shipment)
    {
        var tax = shipment.Tax;
        if (tax is null)
            return;

        var lines = tax.Items.Append(tax.Delivery).Where(line => line.IsConfigured && line.GrossAmount > 0).ToList();
        if (lines.Count == 0)
            return;

        OrderPdfBlocks.Space(section, 6);
        var caption = section.AddParagraph(context.Text(OrderDocumentMessages.GstSummary).ToUpperInvariant());
        OrderPdfBlocks.Style(caption, 7.5, true, OrderPdfTheme.Brand, ParagraphAlignment.Left);
        caption.Format.SpaceAfter = 2;
        caption.Format.KeepWithNext = true;
        var groups = lines.GroupBy(line => line.GstRate).OrderBy(group => group.Key).ToList();
        var showCentral = lines.Any(line => line.CgstAmount + line.SgstAmount + line.UtgstAmount > 0);
        var showIgst = lines.Any(line => line.IgstAmount > 0);
        var headers = new List<string>
        {
            context.Text(OrderDocumentMessages.ColGstRate),
            context.Text(OrderDocumentMessages.ColTaxable)
        };
        if (showCentral)
        {
            headers.Add(context.Text(OrderDocumentMessages.ColCgst));
            headers.Add(context.Text(OrderDocumentMessages.ColSgst));
        }

        if (showIgst)
            headers.Add(context.Text(OrderDocumentMessages.ColIgst));
        headers.Add(context.Text(OrderDocumentMessages.ColTotalGst));
        var first = 2.4;
        var rest = (OrderPdfTheme.ContentWidthCentimeters - first) / (headers.Count - 1);
        var table = OrderPdfBlocks.NewTable(section, headers.Select((_, index) => index == 0 ? first : rest).ToArray());
        table.Borders.Bottom.Width = 0.5;
        table.Borders.Bottom.Color = OrderPdfTheme.Line;
        table.LeftPadding = 4;
        table.RightPadding = 4;
        var header = table.AddRow();
        header.HeadingFormat = true;
        header.KeepWith = groups.Count + 1;
        header.Shading.Color = OrderPdfTheme.BrandSoft;
        for (var index = 0; index < headers.Count; index++)
            OrderPdfBlocks.Write(header.Cells[index], headers[index], 7, true, OrderPdfTheme.BrandDark, index == 0 ? ParagraphAlignment.Left : ParagraphAlignment.Right);

        var remaining = groups.Count;
        foreach (var group in groups)
            AddGstRow(table, context, OrderPdfFormat.Rate(group.Key), group.ToList(), showCentral, showIgst, false).KeepWith = remaining--;

        AddGstRow(table, context, context.Text(OrderDocumentMessages.ColTotal), lines, showCentral, showIgst, true);
        if (!tax.IsConfigured)
        {
            var note = section.AddParagraph(context.Text(OrderDocumentMessages.TaxIncomplete));
            OrderPdfBlocks.Style(note, 7.5, false, OrderPdfTheme.Amber, ParagraphAlignment.Left);
            note.Format.SpaceBefore = 3;
        }
    }

    /// <summary>Adds one row of the GST summary.</summary>
    /// <param name="table">The summary table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="label">The first-column text.</param>
    /// <param name="lines">The tax lines the row adds up.</param>
    /// <param name="showCentral">True when the CGST and SGST columns are shown.</param>
    /// <param name="showIgst">True when the IGST column is shown.</param>
    /// <param name="isTotal">True for the bold total row.</param>
    /// <returns>The added row.</returns>
    private static Row AddGstRow(Table table, OrderPdfContext context, string label, IReadOnlyList<Entities.Tax.OrderTaxLine> lines, bool showCentral, bool showIgst, bool isTotal)
    {
        var row = table.AddRow();
        if (isTotal)
            row.Shading.Color = OrderPdfTheme.Zebra;

        var values = new List<string>
        {
            label,
            context.Number(lines.Sum(line => line.TaxableAmount))
        };
        if (showCentral)
        {
            values.Add(context.Number(lines.Sum(line => line.CgstAmount)));
            values.Add(context.Number(lines.Sum(line => line.SgstAmount + line.UtgstAmount)));
        }

        if (showIgst)
            values.Add(context.Number(lines.Sum(line => line.IgstAmount)));
        values.Add(context.Number(lines.Sum(line => line.TaxAmount)));
        for (var index = 0; index < values.Count; index++)
            OrderPdfBlocks.Write(row.Cells[index], values[index], 8, isTotal, null, index == 0 ? ParagraphAlignment.Left : ParagraphAlignment.Right);

        return row;
    }

    /// <summary>Adds one product row with its recorded GST split.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="columns">The table columns.</param>
    /// <param name="item">The ordered item.</param>
    /// <param name="line">The matching recorded tax line, if any.</param>
    /// <param name="position">The one-based row number.</param>
    /// <param name="withDiscount">True when the table has the amount and discount columns.</param>
    private static void AddItemRow(Table table, OrderPdfContext context, IReadOnlyList<(string Header, double Width, ParagraphAlignment Align)> columns, Entities.Orders.OrderItemSummary item, Entities.Tax.OrderTaxLine? line, int position, bool withDiscount)
    {
        var row = StartRow(table, position);
        var cells = new List<string>
        {
            position.ToString(System.Globalization.CultureInfo.InvariantCulture),
            string.Empty,
            OrderPdfFormat.Quantity(item.Quantity),
            context.Number(item.UnitPrice)
        };
        AddAmountCells(cells, context, item.LineTotal, line, withDiscount, columns.Count);
        FillRow(row, columns, cells);
        var detail = string.Join(" | ", new[] { item.UnitName, string.IsNullOrWhiteSpace(line?.HsnCode) ? null : context.Text(OrderDocumentMessages.ColHsn) + " " + line.HsnCode }.Where(part => !string.IsNullOrWhiteSpace(part)));
        WriteItemCell(row.Cells[1], item.ProductName, detail);
    }

    /// <summary>Adds the delivery charge row.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="columns">The table columns.</param>
    /// <param name="shipment">The shop order.</param>
    /// <param name="line">The recorded tax line of the delivery charge, if any.</param>
    /// <param name="position">The one-based row number.</param>
    /// <param name="withDiscount">True when the table has the amount and discount columns.</param>
    private static void AddDeliveryRow(Table table, OrderPdfContext context, IReadOnlyList<(string Header, double Width, ParagraphAlignment Align)> columns, Entities.Orders.OrderShipmentDocument shipment, Entities.Tax.OrderTaxLine? line, int position, bool withDiscount)
    {
        var row = StartRow(table, position);
        var cells = new List<string>
        {
            position.ToString(System.Globalization.CultureInfo.InvariantCulture),
            string.Empty,
            Dash,
            Dash
        };
        AddAmountCells(cells, context, shipment.DeliveryFee, line, withDiscount, columns.Count);
        FillRow(row, columns, cells);
        var sac = string.IsNullOrWhiteSpace(line?.HsnCode) ? null : context.Text(OrderDocumentMessages.ColHsn) + " " + line.HsnCode;
        WriteItemCell(row.Cells[1], context.Text(OrderDocumentMessages.DeliveryCharges), sac ?? string.Empty);
    }

    /// <summary>Adds the amount, discount, taxable value, GST rate, GST and total cells for a line.</summary>
    /// <param name="cells">The cell texts built so far.</param>
    /// <param name="context">The document context.</param>
    /// <param name="amount">The line amount before discount, including GST.</param>
    /// <param name="line">The recorded tax line, if any.</param>
    /// <param name="withDiscount">True when the table has the amount and discount columns.</param>
    /// <param name="columnCount">The number of table columns.</param>
    private static void AddAmountCells(List<string> cells, OrderPdfContext context, decimal amount, Entities.Tax.OrderTaxLine? line, bool withDiscount, int columnCount)
    {
        var withTax = columnCount > 5;
        if (!withTax)
        {
            cells.Add(context.Number(amount));

            return;
        }

        var discount = line?.DiscountAmount ?? 0;
        if (withDiscount)
        {
            cells.Add(context.Number(amount));
            cells.Add(discount > 0 ? "-" + context.Number(discount) : Dash);
        }

        var configured = line is not null && line.IsConfigured;
        cells.Add(configured ? context.Number(line!.TaxableAmount) : Dash);
        cells.Add(configured ? OrderPdfFormat.Rate(line!.GstRate) : Dash);
        cells.Add(configured ? context.Number(line!.TaxAmount) : Dash);
        cells.Add(context.Number(amount - discount));
    }

    /// <summary>Adds the Shop total rows (and a discount row when no GST split was recorded) under the item table.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="context">The document context.</param>
    /// <param name="columnCount">The number of table columns.</param>
    /// <param name="shipment">The shop order.</param>
    /// <param name="withTax">True when GST columns are shown, so line totals already include the discount.</param>
    private static void AddShopTotalRows(Table table, OrderPdfContext context, int columnCount, Entities.Orders.OrderShipmentDocument shipment, bool withTax)
    {
        var discount = shipment.DiscountAmount ?? 0;
        if (!withTax && discount > 0)
            AddSummaryRow(table, columnCount, context.Text(OrderDocumentMessages.Discount), "-" + context.Number(discount), false);

        var total = shipment.GrandTotal ?? shipment.Subtotal + shipment.DeliveryFee - discount;
        AddSummaryRow(table, columnCount, context.Text(OrderDocumentMessages.ShopTotal), context.Number(total), true);
    }

    /// <summary>Adds a row whose label is merged across all but the last column.</summary>
    /// <param name="table">The item table.</param>
    /// <param name="columnCount">The number of table columns.</param>
    /// <param name="label">The row label.</param>
    /// <param name="value">The amount text.</param>
    /// <param name="bold">True for a bold row.</param>
    private static void AddSummaryRow(Table table, int columnCount, string label, string value, bool bold)
    {
        var row = table.AddRow();
        row.Cells[0].MergeRight = columnCount - 2;
        row.Shading.Color = bold ? OrderPdfTheme.BrandSoft : Colors.White;
        OrderPdfBlocks.Write(row.Cells[0], label, 8.5, bold, null, ParagraphAlignment.Right);
        OrderPdfBlocks.Write(row.Cells[columnCount - 1], value, 8.5, bold, null, ParagraphAlignment.Right);
    }

    /// <summary>Adds a table row with zebra shading on even rows.</summary>
    /// <param name="table">The table.</param>
    /// <param name="position">The one-based row number.</param>
    /// <returns>The row.</returns>
    private static Row StartRow(Table table, int position)
    {
        var row = table.AddRow();
        row.VerticalAlignment = VerticalAlignment.Top;
        if (position % 2 == 0)
            row.Shading.Color = OrderPdfTheme.Zebra;

        return row;
    }

    /// <summary>Writes the cell texts of a row; the second cell is filled separately as it holds two lines.</summary>
    /// <param name="row">The row.</param>
    /// <param name="columns">The table columns.</param>
    /// <param name="cells">The cell texts.</param>
    private static void FillRow(Row row, IReadOnlyList<(string Header, double Width, ParagraphAlignment Align)> columns, IReadOnlyList<string> cells)
    {
        for (var index = 0; index < cells.Count && index < columns.Count; index++)
        {
            if (index == 1)
                continue;

            var last = index == cells.Count - 1;
            OrderPdfBlocks.Write(row.Cells[index], cells[index], 8, last && columns.Count > 5, index == 0 ? OrderPdfTheme.Muted : null, columns[index].Align);
        }
    }

    /// <summary>Writes the item name and a small muted second line.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="name">The item name.</param>
    /// <param name="detail">The pack size and HSN/SAC text.</param>
    private static void WriteItemCell(Cell cell, string name, string detail)
    {
        OrderPdfBlocks.Write(cell, name, 8.5, true);
        if (!string.IsNullOrWhiteSpace(detail))
            OrderPdfBlocks.Write(cell, detail, 7, false, OrderPdfTheme.Muted);
    }

    /// <summary>Finds the recorded tax line of an ordered item.</summary>
    /// <param name="tax">The shop tax summary, if any.</param>
    /// <param name="item">The ordered item.</param>
    /// <param name="position">The zero-based position of the item.</param>
    /// <param name="used">The tax lines already matched.</param>
    /// <returns>The tax line, or null when no GST split was recorded for the item.</returns>
    private static Entities.Tax.OrderTaxLine? FindTaxLine(Entities.Tax.ShipmentTaxSummary? tax, Entities.Orders.OrderItemSummary item, int position, HashSet<Entities.Tax.OrderTaxLine> used)
    {
        if (tax is null)
            return null;

        var byPosition = position < tax.Items.Count ? tax.Items[position] : null;
        var match = byPosition is not null && byPosition.ProductVariantId == item.ProductVariantId && !used.Contains(byPosition) ? byPosition : tax.Items.FirstOrDefault(line => line.ProductVariantId == item.ProductVariantId && !used.Contains(line));
        if (match is not null)
            used.Add(match);

        return match;
    }

    /// <summary>Adds a muted label and a value line to a cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="label">The label.</param>
    /// <param name="value">The value.</param>
    private static void AddDetail(Cell cell, string label, string value)
    {
        var paragraph = cell.AddParagraph();
        OrderPdfBlocks.Style(paragraph, 8.5, false, OrderPdfTheme.Ink, ParagraphAlignment.Left);
        paragraph.Format.SpaceAfter = 1;
        var caption = paragraph.AddFormattedText(label + ": ");
        caption.Color = OrderPdfTheme.Muted;
        caption.Size = 8;
        paragraph.AddText(value);
    }

    /// <summary>Adds one line of muted label and value pairs separated by a bullet.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="facts">The label and value pairs.</param>
    private static void AddDetails(Cell cell, IReadOnlyList<(string Label, string Value)> facts)
    {
        var paragraph = cell.AddParagraph();
        OrderPdfBlocks.Style(paragraph, 8.5, false, OrderPdfTheme.Ink, ParagraphAlignment.Left);
        paragraph.Format.SpaceAfter = 1;
        for (var index = 0; index < facts.Count; index++)
        {
            if (index > 0)
            {
                var separator = paragraph.AddFormattedText("    |    ");
                separator.Color = OrderPdfTheme.Line;
            }

            var caption = paragraph.AddFormattedText(facts[index].Label + ": ");
            caption.Color = OrderPdfTheme.Muted;
            caption.Size = 8;
            paragraph.AddText(facts[index].Value);
        }
    }

    /// <summary>Formats a state as Name (code).</summary>
    /// <param name="name">The state name, if known.</param>
    /// <param name="code">The GST state code.</param>
    /// <returns>The text.</returns>
    private static string StateText(string? name, string code)
    {
        return string.IsNullOrWhiteSpace(name) ? code : $"{name} ({code})";
    }
}
