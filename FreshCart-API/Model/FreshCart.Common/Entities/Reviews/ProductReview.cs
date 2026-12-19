using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Reviews;
public sealed class ProductReview : PagedRecord
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid UserId { get; set; }

    public Guid OrderItemId { get; set; }

    public byte Rating { get; set; }

    public string? Comment { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedOn { get; set; }
}
