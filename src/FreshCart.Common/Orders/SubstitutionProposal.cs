using System.ComponentModel.DataAnnotations;
namespace FreshCart.Common.Orders;

public sealed class SubstitutionProposal
{
    public Guid Id { get; set; }
    public Guid ShopOrderId { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    public string OriginalProductName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string UnitName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PreviousGrandTotal { get; set; }
    public decimal ProposedGrandTotal { get; set; }
    public decimal GstRate { get; set; }
    public string? HsnCode { get; set; }
    public string Reason { get; set; } = string.Empty;
    public byte Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? DecidedOn { get; set; }
}

public sealed class SubstitutionProposalRequest
{
    [Range(typeof(decimal), "0.001", "9999999")]
    public decimal? Quantity { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid ProductVariantId { get; set; }
    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;
}

public sealed class SubstitutionDecisionRequest
{
    public bool Approve { get; set; }
}
