using FreshCart.Common.Constants;
using MigraDoc.DocumentObjectModel;

namespace FreshCart.Service.Orders;
/// <summary>Builds the page footer: computer-generated notice, generation time and page X of Y.</summary>
internal static class OrderPdfFooterBuilder
{
    /// <summary>Fills the first-page and later-page footers of a section.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    public static void Add(Section section, OrderPdfContext context)
    {
        Fill(section.Footers.FirstPage, context);
        Fill(section.Footers.Primary, context);
    }

    /// <summary>Writes the footer content into one footer.</summary>
    /// <param name="footer">The footer.</param>
    /// <param name="context">The document context.</param>
    private static void Fill(HeaderFooter footer, OrderPdfContext context)
    {
        var table = OrderPdfBlocks.CreateTable(13.3, 4.5);
        table.LeftPadding = 0;
        table.RightPadding = 0;
        table.Borders.Top.Width = 0.5;
        table.Borders.Top.Color = OrderPdfTheme.Line;
        var row = table.AddRow();
        OrderPdfBlocks.Write(row.Cells[0], context.Text(OrderDocumentMessages.ComputerGenerated), 7, false, OrderPdfTheme.Muted);
        OrderPdfBlocks.Write(row.Cells[0], context.Text(OrderDocumentMessages.GeneratedOn, context.GeneratedAtUtc), 7, false, OrderPdfTheme.Muted);
        var pages = OrderPdfBlocks.Write(row.Cells[1], context.Text(OrderDocumentMessages.Footer), 7.5, false, OrderPdfTheme.Muted, ParagraphAlignment.Right);
        pages.AddPageField();
        pages.AddText(context.Text(OrderDocumentMessages.FooterOf));
        pages.AddNumPagesField();
        footer.Add(table);
    }
}
