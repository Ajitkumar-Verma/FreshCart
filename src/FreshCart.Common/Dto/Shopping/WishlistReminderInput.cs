using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Shopping;
public sealed class WishlistReminderInput
{
    public DateOnly? ReminderOn { get; set; }

    [Range(1, 365, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int? RepeatDays { get; set; }
}
