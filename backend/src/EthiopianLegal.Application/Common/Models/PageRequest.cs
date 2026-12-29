namespace EthiopianLegal.Application.Common.Models;

/// <summary>
/// Query parameters shared by every paged list endpoint.
/// </summary>
public sealed record PageRequest
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;

    /// <summary>Gets the 1-based page number.</summary>
    public int Page { get; init; } = 1;

    /// <summary>Gets the requested page size. Capped at <see cref="MaxPageSize"/>.</summary>
    public int PageSize { get; init; } = DefaultPageSize;

    /// <summary>Gets the normalized values, with defaults applied to out-of-range input.</summary>
    public (int Page, int PageSize) Normalize()
    {
        var page = Page < 1 ? 1 : Page;
        var pageSize = PageSize is < 1 or > MaxPageSize ? DefaultPageSize : PageSize;
        return (page, pageSize);
    }

    /// <summary>Gets the number of items to skip.</summary>
    public int Skip
    {
        get
        {
            var (page, pageSize) = Normalize();
            return (page - 1) * pageSize;
        }
    }
}
