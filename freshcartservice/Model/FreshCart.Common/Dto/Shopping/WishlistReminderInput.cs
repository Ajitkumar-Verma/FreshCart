using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Shopping;
public sealed class WishlistReminderInput
{
    public DateOnly? ReminderOn { get; set; }

    [Range(ValidationLimits.ShoppingWishlistReminderRepeatDaysMinimum, ValidationLimits.ShoppingWishlistReminderRepeatDaysMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public int? RepeatDays { get; set; }
}
