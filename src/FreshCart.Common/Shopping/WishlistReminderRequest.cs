using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Shopping;

public sealed class WishlistReminderRequest
{
    public DateOnly? ReminderOn { get; set; }

    [Range(1, 365)]
    public int? RepeatDays { get; set; }
}
