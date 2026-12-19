namespace FreshCart.Common.Entities.Paging;
/// <summary>Base of every row a paged stored procedure returns: each row carries the number of rows matching the search over all pages.</summary>
public abstract class PagedRecord
{
    /// <summary>Gets or sets the rows matching the search and filters over all pages (<c>COUNT(*) OVER()</c>).</summary>
    public int TotalCount { get; set; }
}
