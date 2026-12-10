namespace FreshCart.Common.Dto.Reports;

/// <summary>Dedicated dto contract for SlotUtilization.</summary>
public sealed class SlotUtilization
{
    public Guid Id { get; set; }

    public string ShopName { get; set; } = string.Empty;

    public string BranchName { get; set; } = string.Empty;

    public TimeSpan StartsAt { get; set; }

    public TimeSpan EndsAt { get; set; }

    public int CurrentDailyCapacity { get; set; }

    public long ReferenceCapacity { get; set; }

    public long Bookings { get; set; }

    public int PeakDailyBookings { get; set; }

    public decimal ReferenceUsagePercent { get; set; }
}
