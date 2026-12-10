using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for WishlistReminderRequest.</summary>
public sealed class SetWishlistReminderRequest
{
    public DateOnly? ReminderOn { get; set; }

    [Range(1, 365, ErrorMessageResourceType = typeof(FreshCart.Common.Resources.ValidationMessages), ErrorMessageResourceName = FreshCart.Common.Constants.ValidationKeys.Range)]
    public int? RepeatDays { get; set; }
}
