using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for ReturnOverview.</summary>
public sealed class ReturnOverview
{
    public IReadOnlyList<DTOs.Orders.ReturnRecord> Requests { get; set; } = Array.Empty<DTOs.Orders.ReturnRecord>();

    public IReadOnlyList<DTOs.Orders.ReturnOption> EligibleItems { get; set; } = Array.Empty<DTOs.Orders.ReturnOption>();
}
