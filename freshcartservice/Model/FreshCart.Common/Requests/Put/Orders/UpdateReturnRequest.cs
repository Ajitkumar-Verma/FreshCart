using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Requests.Put.Orders;

/// <summary>Dedicated input contract for ReturnUpdateRequest.</summary>
public sealed class UpdateReturnRequest
{
    public byte Status { get; set; }

    [MaxLength(ValidationLimits.OrdersReturnUpdateNoteMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Note { get; set; }
}
