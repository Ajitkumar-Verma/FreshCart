using System.Globalization;
using System.Text;

namespace FreshCart.Service.Reports;
internal static class ReportCsv
{
    public static string Cell(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        var start = text.TrimStart();
        if ((start.Length > 0 && "=+-@".Contains(start[0])) || (text.Length > 0 && char.IsControl(text[0])))
            text = "'" + text;

        return "\"" + text.Replace("\"", "\"\"") + "\"";
    }

    public static byte[] Render(IEnumerable<object? []> rows)
    {
        return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(string.Join("\r\n", rows.Select(row => string.Join(",", row.Select(Cell)))) + "\r\n")).ToArray();
    }
}
