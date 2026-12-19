using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Shopping;
public sealed class WishlistPageRecord : PagedRecord
{
    public DateOnly? ReminderOn { get; set; }

    public int? RepeatDays { get; set; }

    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
}
