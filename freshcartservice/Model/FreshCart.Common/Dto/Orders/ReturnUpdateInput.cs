using System.ComponentModel.DataAnnotations;

namespace FreshCart.Common.Dto.Orders;
public sealed class ReturnUpdateInput
{
    public byte Status { get; set; }

    [MaxLength(ValidationLimits.OrdersReturnUpdateNoteMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Note { get; set; }
}
