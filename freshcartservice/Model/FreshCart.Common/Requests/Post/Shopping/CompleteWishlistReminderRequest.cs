using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Post.Shopping;

/// <summary>Dedicated input contract for WishlistReminderRequest.</summary>
public sealed class CompleteWishlistReminderRequest
{
    public DateOnly? ReminderOn { get; set; }

    [Range(ValidationLimits.ShoppingWishlistReminderRepeatDaysMinimum, ValidationLimits.ShoppingWishlistReminderRepeatDaysMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int? RepeatDays { get; set; }
}
