using EthiopianLegal.Application.Library;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Interfaces;

/// <summary>
/// Stores the legal library: sources, versions and articles. Implemented in Infrastructure.
/// </summary>
public interface ILegalLibraryRepository
{
    /// <summary>Returns a source with its versions and articles, or <c>null</c>.</summary>
    Task<LegalSource?> FindSourceAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Checks whether another source already uses the reference number in that jurisdiction and type.</summary>
    Task<bool> ReferenceExistsAsync(
        Jurisdiction jurisdiction,
        LegalSourceType sourceType,
        string referenceNumber,
        Guid? excludeSourceId,
        CancellationToken cancellationToken = default);

    /// <summary>Adds a new source to the store.</summary>
    Task AddSourceAsync(LegalSource source, CancellationToken cancellationToken = default);

    /// <summary>Marks a newly created source version and its articles as added.</summary>
    Task AttachNewVersionAsync(LegalSourceVersion version, CancellationToken cancellationToken = default);

    /// <summary>Returns one page of sources for administrators.</summary>
    Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListSourcesAsync(
        LegalSourceListFilter filter,
        CancellationToken cancellationToken = default);

    /// <summary>Returns one page of published sources for the library.</summary>
    Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListPublishedAsync(
        PublishedSourceFilter filter,
        CancellationToken cancellationToken = default);

    /// <summary>Returns one page of articles from published and indexed sources that match the query.</summary>
    Task<(IReadOnlyList<LegalArticle> Items, int TotalCount)> SearchPublishedArticlesAsync(
        string query,
        Jurisdiction? jurisdiction,
        int skip,
        int take,
        CancellationToken cancellationToken = default);

    /// <summary>Saves pending changes.</summary>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
