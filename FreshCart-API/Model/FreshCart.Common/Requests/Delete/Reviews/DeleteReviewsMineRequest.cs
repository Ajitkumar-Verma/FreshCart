namespace FreshCart.Common.Requests.Delete.Reviews;

/// <summary>Route values accepted by Reviews.DeleteMine.</summary>
public sealed class DeleteReviewsMineRequest
{
    public Guid ReviewId { get; set; }
}
