using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Application.Library;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core implementation of <see cref="ILegalLibraryRepository"/>.
/// </summary>
public sealed class LegalLibraryRepository(LegalAssistanceDbContext context) : ILegalLibraryRepository
{
    public async Task<LegalSource?> FindSourceAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.LegalSources
            .Include(source => source.Versions)
            .ThenInclude(version => version.Articles)
            .FirstOrDefaultAsync(source => source.Id == id, cancellationToken);

    public async Task<bool> ReferenceExistsAsync(
        Jurisdiction jurisdiction,
        LegalSourceType sourceType,
        string referenceNumber,
        Guid? excludeSourceId,
        CancellationToken cancellationToken = default)
    {
        var normalized = referenceNumber.Trim().ToLowerInvariant();

        var query = context.LegalSources.Where(source =>
            source.Jurisdiction == jurisdiction &&
            source.SourceType == sourceType &&
            source.ReferenceNumber.ToLower() == normalized);

        if (excludeSourceId is not null)
        {
            var excluded = excludeSourceId.Value;
            query = query.Where(source => source.Id != excluded);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddSourceAsync(LegalSource source, CancellationToken cancellationToken = default) =>
        await context.LegalSources.AddAsync(source, cancellationToken);

    public Task AttachNewVersionAsync(LegalSourceVersion version, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(version);

        var versionEntry = context.Entry(version);
        versionEntry.State = versionEntry.State == EntityState.Detached
            ? EntityState.Added
            : EntityState.Added;

        foreach (var article in version.Articles)
        {
            var articleEntry = context.Entry(article);
            articleEntry.State = EntityState.Added;
        }

        return Task.CompletedTask;
    }

    public async Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListSourcesAsync(
        LegalSourceListFilter filter,
        CancellationToken cancellationToken = default)
    {
        IQueryable<LegalSource> query = context.LegalSources.AsNoTracking();

        if (filter.Status is not null)
        {
            var status = filter.Status.Value;
            query = query.Where(source => source.Status == status);
        }

        if (filter.Jurisdiction is not null)
        {
            var jurisdiction = filter.Jurisdiction.Value;
            query = query.Where(source => source.Jurisdiction == jurisdiction);
        }

        if (filter.SourceType is not null)
        {
            var sourceType = filter.SourceType.Value;
            query = query.Where(source => source.SourceType == sourceType);
        }

        if (filter.Search is not null)
        {
            var term = filter.Search.ToLowerInvariant();
            query = query.Where(source =>
                source.Title.ToLower().Contains(term) ||
                source.ReferenceNumber.ToLower().Contains(term) ||
                source.IssuingBody.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(source => source.UpdatedAt)
            .Skip(filter.Skip)
            .Take(filter.Take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListPublishedAsync(
        PublishedSourceFilter filter,
        CancellationToken cancellationToken = default)
    {
        IQueryable<LegalSource> query = context.LegalSources
            .AsNoTracking()
            .Where(source => source.Status == LegalSourceStatus.Published);

        if (filter.Jurisdiction is not null)
        {
            var jurisdiction = filter.Jurisdiction.Value;
            query = query.Where(source => source.Jurisdiction == jurisdiction);
        }

        if (filter.SourceType is not null)
        {
            var sourceType = filter.SourceType.Value;
            query = query.Where(source => source.SourceType == sourceType);
        }

        if (filter.Language is not null)
        {
            var language = filter.Language;
            query = query.Where(source => source.LanguageCode == language);
        }

        if (filter.Search is not null)
        {
            var term = filter.Search.ToLowerInvariant();
            query = query.Where(source =>
                source.Title.ToLower().Contains(term) ||
                source.ReferenceNumber.ToLower().Contains(term) ||
                source.IssuingBody.ToLower().Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(source => source.Title)
            .Skip(filter.Skip)
            .Take(filter.Take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(IReadOnlyList<LegalArticle> Items, int TotalCount)> SearchPublishedArticlesAsync(
        string query,
        Jurisdiction? jurisdiction,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var term = query.Trim().ToLowerInvariant();

        IQueryable<LegalArticle> articles = context.LegalArticles
            .AsNoTracking()
            .Include(article => article.Version)
            .ThenInclude(version => version!.Source)
            .Where(article =>
                article.Version!.Source!.Status == LegalSourceStatus.Published &&
                article.Version.Source.IndexStatus == LegalIndexStatus.Indexed);

        if (jurisdiction is not null)
        {
            var value = jurisdiction.Value;
            articles = articles.Where(article => article.Version!.Source!.Jurisdiction == value);
        }

        articles = articles.Where(article =>
            article.Content.ToLower().Contains(term) ||
            (article.Heading != null && article.Heading.ToLower().Contains(term)) ||
            article.ArticleNumber.ToLower().Contains(term) ||
            article.Version!.Source!.Title.ToLower().Contains(term) ||
            article.Version.Source.ReferenceNumber.ToLower().Contains(term) ||
            article.Version.Source.IssuingBody.ToLower().Contains(term));

        var totalCount = await articles.CountAsync(cancellationToken);
        var items = await articles
            .OrderBy(article => article.Version!.Source!.Title)
            .ThenBy(article => article.Version!.VersionNumber)
            .ThenBy(article => article.Sequence)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
