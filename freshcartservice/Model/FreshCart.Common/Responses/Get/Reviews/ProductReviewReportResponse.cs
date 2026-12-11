namespace FreshCart.Common.Responses.Get.Reviews;

/// <summary>Dedicated response contract for ProductReviewReport.</summary>
public sealed class ProductReviewReportResponse
{
    public Guid Id { get; set; }

    public Guid ReviewId { get; set; }

    public Guid ReporterUserId { get; set; }

    public string Reason { get; set; } = string.Empty;

    public byte Status { get; set; }

    public string? Resolution { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ReviewedOn { get; set; }
}
