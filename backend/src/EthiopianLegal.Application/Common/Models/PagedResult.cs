namespace EthiopianLegal.Application.Common.Models;

/// <summary>
/// One page of a larger result set. All list endpoints use this shape.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record PagedResult<T>
{
    public PagedResult(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
    {
        Items = items;
        Page = page;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    /// <summary>Gets the items on this page.</summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>Gets the 1-based page number.</summary>
    public int Page { get; }

    /// <summary>Gets the requested page size.</summary>
    public int PageSize { get; }

    /// <summary>Gets the total number of items across all pages.</summary>
    public int TotalCount { get; }
}
