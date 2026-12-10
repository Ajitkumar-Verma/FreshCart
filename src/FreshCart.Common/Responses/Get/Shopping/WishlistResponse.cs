namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for Wishlist.</summary>
public sealed class WishlistResponse
{
    public DateOnly? ReminderOn { get; set; }

    public int? RepeatDays { get; set; }

    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;
}
