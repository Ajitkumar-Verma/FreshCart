using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

namespace FreshCart.Service.Orders;
/// <summary>Small MigraDoc helpers for borderless tables, styled text and notice boxes.</summary>
internal static class OrderPdfBlocks
{
    /// <summary>Adds a borderless table with the given column widths (centimeters) to a section.</summary>
    /// <param name="section">The section.</param>
    /// <param name="widths">The column widths in centimeters.</param>
    /// <returns>The table.</returns>
    public static Table NewTable(Section section, params double[] widths)
    {
        var table = CreateTable(widths);
        section.Add(table);

        return table;
    }

    /// <summary>Creates a borderless table with the given column widths (centimeters) that is not yet part of a document element.</summary>
    /// <param name="widths">The column widths in centimeters.</param>
    /// <returns>The table.</returns>
    public static Table CreateTable(params double[] widths)
    {
        var table = new Table();
        table.Borders.Visible = false;
        table.TopPadding = 2;
        table.BottomPadding = 2;
        table.LeftPadding = 4;
        table.RightPadding = 4;
        foreach (var width in widths)
            table.AddColumn(Unit.FromCentimeter(width));

        return table;
    }

    /// <summary>Writes a styled paragraph into a table cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="text">The text.</param>
    /// <param name="size">The font size in points.</param>
    /// <param name="bold">True for bold text.</param>
    /// <param name="color">The text colour, or null for the ink colour.</param>
    /// <param name="alignment">The paragraph alignment.</param>
    /// <returns>The paragraph.</returns>
    public static Paragraph Write(Cell cell, string text, double size = 9, bool bold = false, Color? color = null, ParagraphAlignment alignment = ParagraphAlignment.Left)
    {
        var paragraph = cell.AddParagraph(text);
        Style(paragraph, size, bold, color, alignment);

        return paragraph;
    }

    /// <summary>Applies size, weight, colour and alignment to a paragraph.</summary>
    /// <param name="paragraph">The paragraph.</param>
    /// <param name="size">The font size in points.</param>
    /// <param name="bold">True for bold text.</param>
    /// <param name="color">The text colour, or null for the ink colour.</param>
    /// <param name="alignment">The paragraph alignment.</param>
    public static void Style(Paragraph paragraph, double size, bool bold, Color? color, ParagraphAlignment alignment)
    {
        paragraph.Format.Font.Size = size;
        paragraph.Format.Font.Bold = bold;
        paragraph.Format.Font.Color = color ?? OrderPdfTheme.Ink;
        paragraph.Format.Alignment = alignment;
        paragraph.Format.SpaceAfter = 0;
        paragraph.Format.SpaceBefore = 0;
    }

    /// <summary>Writes a small muted label above a value in a cell.</summary>
    /// <param name="cell">The cell.</param>
    /// <param name="label">The label.</param>
    /// <param name="value">The value.</param>
    /// <returns>The value paragraph.</returns>
    public static Paragraph LabelledValue(Cell cell, string label, string value)
    {
        Write(cell, label.ToUpperInvariant(), 6.5, false, OrderPdfTheme.Muted);
        return Write(cell, value, 9.5, true);
    }

    /// <summary>Adds a spacer paragraph of the given height.</summary>
    /// <param name="section">The section.</param>
    /// <param name="points">The height in points.</param>
    public static void Space(Section section, double points)
    {
        var paragraph = section.AddParagraph();
        paragraph.Format.SpaceAfter = 0;
        paragraph.Format.SpaceBefore = 0;
        paragraph.Format.Font.Size = 1;
        paragraph.Format.LineSpacingRule = LineSpacingRule.Exactly;
        paragraph.Format.LineSpacing = points;
    }

    /// <summary>Adds a boxed notice with a coloured left edge.</summary>
    /// <param name="section">The section.</param>
    /// <param name="text">The notice text.</param>
    /// <param name="edge">The left edge colour.</param>
    /// <param name="fill">The background colour.</param>
    /// <param name="title">An optional bold first line.</param>
    public static void Notice(Section section, string text, Color edge, Color fill, string? title = null)
    {
        var table = NewTable(section, OrderPdfTheme.ContentWidthCentimeters);
        table.TopPadding = 5;
        table.BottomPadding = 5;
        table.LeftPadding = 9;
        var row = table.AddRow();
        row.Shading.Color = fill;
        row.Cells[0].Borders.Left.Width = 3;
        row.Cells[0].Borders.Left.Color = edge;
        if (title is not null)
            Write(row.Cells[0], title, 9, true, edge);
        Write(row.Cells[0], text, 8.5, false, OrderPdfTheme.Ink);
        Space(section, 8);
    }
}
