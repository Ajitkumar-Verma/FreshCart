namespace FreshCart.Common.Contracts;
/// <summary>The sort keys one paged list allows, its default key and the default direction; every list declares one in <see cref="ListSortKeys"/>.</summary>
public sealed class SortSpec
{
    /// <summary>Initializes a new instance of the <see cref="SortSpec"/> class.</summary>
    /// <param name="allowed">The sort keys the list accepts (matched case-insensitively); the stored procedure orders by the same keys.</param>
    /// <param name="defaultKey">The key used when the request names none; it must be one of <paramref name="allowed"/>.</param>
    /// <param name="defaultDescending">Whether the default order is descending.</param>
    public SortSpec(IReadOnlyList<string> allowed, string defaultKey, bool defaultDescending = false)
    {
        Allowed = allowed;
        Default = defaultKey;
        DefaultDescending = defaultDescending;
    }

    /// <summary>Gets or sets the sort keys the list accepts.</summary>
    public IReadOnlyList<string> Allowed { get; set; }

    /// <summary>Gets or sets the key used when the request names none.</summary>
    public string Default { get; set; }

    /// <summary>Gets or sets a value indicating whether the default order is descending.</summary>
    public bool DefaultDescending { get; set; }
}
