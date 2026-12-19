using System.Globalization;
using System.Text;

namespace FreshCart.Service.Orders;
/// <summary>Formats amounts, quantities and Indian rupee amounts in words for the invoice PDF.</summary>
internal static class OrderPdfFormat
{
    private static readonly string[] Ones =
    {
        "", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen", "Seventeen", "Eighteen", "Nineteen"
    };

    private static readonly string[] Tens =
    {
        "", "", "Twenty", "Thirty", "Forty", "Fifty", "Sixty", "Seventy", "Eighty", "Ninety"
    };

    /// <summary>Formats an amount with two decimals, grouped in the Indian way (12,34,567.80) for rupees.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="indianGrouping">True to group as lakh and crore, false for thousands.</param>
    /// <returns>The formatted number without a currency symbol.</returns>
    public static string Number(decimal amount, bool indianGrouping)
    {
        var rounded = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        var parts = Math.Abs(rounded).ToString("0.00", CultureInfo.InvariantCulture).Split('.');
        var whole = parts[0];
        var grouped = indianGrouping ? GroupIndian(whole) : GroupThousands(whole);

        return (rounded < 0 ? "-" : string.Empty) + grouped + "." + parts[1];
    }

    /// <summary>Formats a quantity without trailing zeros.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The quantity text.</returns>
    public static string Quantity(decimal quantity)
    {
        return quantity.ToString("0.###", CultureInfo.InvariantCulture);
    }

    /// <summary>Formats a GST rate without trailing zeros, for example 5% or 12.5%.</summary>
    /// <param name="rate">The rate percentage.</param>
    /// <returns>The rate text.</returns>
    public static string Rate(decimal rate)
    {
        return rate.ToString("0.##", CultureInfo.InvariantCulture) + "%";
    }

    /// <summary>Writes an amount of Indian rupees in words, for example "Indian Rupees One Hundred Five and Fifty Paise Only".</summary>
    /// <param name="amount">The non-negative amount.</param>
    /// <returns>The words, or null when the amount is negative or above 99 crore.</returns>
    public static string? RupeesInWords(decimal amount)
    {
        var rounded = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        if (rounded < 0 || rounded >= 1000000000m)
            return null;

        var rupees = (long)decimal.Truncate(rounded);
        var paise = (int)decimal.Round((rounded - rupees) * 100);
        var builder = new StringBuilder("Indian Rupees ");
        builder.Append(rupees == 0 ? "Zero" : Words(rupees));
        if (paise > 0)
            builder.Append(" and ").Append(Words(paise)).Append(" Paise");

        return builder.Append(" Only").ToString();
    }

    /// <summary>Groups digits in threes.</summary>
    /// <param name="digits">The whole-number digits.</param>
    /// <returns>The grouped digits.</returns>
    private static string GroupThousands(string digits)
    {
        return long.Parse(digits, CultureInfo.InvariantCulture).ToString("#,##0", CultureInfo.InvariantCulture);
    }

    /// <summary>Groups digits as the last three, then pairs.</summary>
    /// <param name="digits">The whole-number digits.</param>
    /// <returns>The grouped digits.</returns>
    private static string GroupIndian(string digits)
    {
        if (digits.Length <= 3)
            return digits;

        var head = digits[..^3];
        var groups = new List<string>();
        while (head.Length > 2)
        {
            groups.Insert(0, head[^2..]);
            head = head[..^2];
        }

        if (head.Length > 0)
            groups.Insert(0, head);

        return string.Join(",", groups) + "," + digits[^3..];
    }

    /// <summary>Writes a positive whole number in words using crore, lakh and thousand.</summary>
    /// <param name="value">The number, below 1,000,000,000.</param>
    /// <returns>The words.</returns>
    private static string Words(long value)
    {
        var parts = new List<string>();
        var units = new (long Size, string Name)[]
        {
            (10000000, "Crore"),
            (100000, "Lakh"),
            (1000, "Thousand"),
            (100, "Hundred")
        };
        foreach (var (size, name) in units)
        {
            if (value >= size)
            {
                parts.Add(Words(value / size) + " " + name);
                value %= size;
            }
        }

        if (value > 0)
            parts.Add(value < 20 ? Ones[value] : Tens[value / 10] + (value % 10 > 0 ? " " + Ones[value % 10] : string.Empty));

        return string.Join(" ", parts);
    }
}
