using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for WishlistReminderRequest.</summary>
public sealed class SetWishlistReminderRequest
{
    public DateOnly? ReminderOn { get; set; }

    [Range(ValidationLimits.ShoppingWishlistReminderRepeatDaysMinimum, ValidationLimits.ShoppingWishlistReminderRepeatDaysMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int? RepeatDays { get; set; }
}
