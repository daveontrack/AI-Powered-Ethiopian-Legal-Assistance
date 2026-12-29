using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Library;

/// <summary>
/// Legal library workflow. Administrators create sources, add versions and articles,
/// submit them for verification, verify, publish, withdraw or repeal them, and run the
/// research indexing step. Any caller can read published sources and search indexed articles.
/// </summary>
public sealed class LegalLibraryService(
    ICurrentUser currentUser,
    ILegalLibraryRepository library,
    IAuditWriter auditTrail,
    IClock clock)
{
    /// <summary>Creates a draft source.</summary>
    public async Task<LegalSource> CreateSourceAsync(
        LegalSourceMetadataInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        await EnsureReferenceAvailableAsync(input, excludeSourceId: null, cancellationToken);

        var source = LegalSource.CreateDraft(
            input.Title,
            input.Jurisdiction,
            input.SourceType,
            input.ReferenceNumber,
            input.IssuingBody,
            input.LanguageCode,
            input.Summary,
            input.PublicationDate,
            input.EffectiveDate);

        await library.AddSourceAsync(source, cancellationToken);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-created", source, cancellationToken);
        return source;
    }

    /// <summary>Updates the metadata of a draft or withdrawn source.</summary>
    public async Task<LegalSource> UpdateMetadataAsync(
        Guid id,
        LegalSourceMetadataInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var source = await GetSourceAsync(id, cancellationToken);
        await EnsureReferenceAvailableAsync(input, excludeSourceId: id, cancellationToken);

        source.UpdateMetadata(
            input.Title,
            input.Jurisdiction,
            input.SourceType,
            input.ReferenceNumber,
            input.IssuingBody,
            input.LanguageCode,
            input.Summary,
            input.PublicationDate,
            input.EffectiveDate);

        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-updated", source, cancellationToken);
        return source;
    }

    /// <summary>Adds a new version with articles to a draft or withdrawn source.</summary>
    public async Task<LegalSource> AddVersionAsync(
        Guid id,
        AddLegalSourceVersionInput input,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);

        var source = await GetSourceAsync(id, cancellationToken);
        var drafts = (input.Articles ?? [])
            .Select(article => new LegalArticleDraft(article.ArticleNumber, article.Heading, article.Content, article.Sequence));

        var version = source.AddVersion(input.ChangeNote, input.EffectiveFrom, drafts);
        await library.AttachNewVersionAsync(version, cancellationToken);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-version-added", source, cancellationToken);
        return source;
    }

    /// <summary>Submits a draft or withdrawn source for verification.</summary>
    public async Task<LegalSource> SubmitForReviewAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);
        source.SubmitForReview();
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-submitted", source, cancellationToken);
        return source;
    }

    /// <summary>Verifies a source that is in review.</summary>
    public async Task<LegalSource> VerifyAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);
        source.Verify(RequireActor(), clock.UtcNow);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-verified", source, cancellationToken);
        return source;
    }

    /// <summary>Publishes a verified source and queues it for indexing.</summary>
    public async Task<LegalSource> PublishAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);
        source.Publish(RequireActor(), clock.UtcNow);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-published", source, cancellationToken);
        return source;
    }

    /// <summary>Withdraws a published source.</summary>
    public async Task<LegalSource> WithdrawAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);
        source.Withdraw(clock.UtcNow);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-withdrawn", source, cancellationToken);
        return source;
    }

    /// <summary>Repeals a published or withdrawn source.</summary>
    public async Task<LegalSource> RepealAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);
        source.Repeal(clock.UtcNow);
        await library.SaveChangesAsync(cancellationToken);
        await RecordAsync("library.source-repealed", source, cancellationToken);
        return source;
    }

    /// <summary>Runs the research indexing step for a published source.</summary>
    public async Task<LegalSource> IndexAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await GetSourceAsync(id, cancellationToken);

        if (source.Status != LegalSourceStatus.Published)
        {
            throw new DomainException("Only a published source can be indexed.");
        }

        var now = clock.UtcNow;
        if (source.Versions.Any(version => version.Articles.Count > 0))
        {
            source.MarkIndexed(now);
            await library.SaveChangesAsync(cancellationToken);
            await RecordAsync("library.source-indexed", source, cancellationToken);
        }
        else
        {
            source.MarkIndexFailed("The source has no articles to index.", now);
            await library.SaveChangesAsync(cancellationToken);
            await RecordAsync("library.source-index-failed", source, cancellationToken);
        }

        return source;
    }

    /// <summary>Returns a source with versions and articles for administrators.</summary>
    public async Task<LegalSource> GetSourceAsync(Guid id, CancellationToken cancellationToken = default) =>
        await library.FindSourceAsync(id, cancellationToken)
        ?? throw new NotFoundException("Legal source", id);

    /// <summary>Returns one page of sources for administrators.</summary>
    public async Task<PagedResult<LegalSource>> ListSourcesAsync(
        LegalSourceStatus? status,
        Jurisdiction? jurisdiction,
        LegalSourceType? sourceType,
        string? search,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);

        var (page, pageSize) = pageRequest.Normalize();
        var filter = new LegalSourceListFilter(
            status,
            jurisdiction,
            sourceType,
            string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            (page - 1) * pageSize,
            pageSize);

        var (items, totalCount) = await library.ListSourcesAsync(filter, cancellationToken);
        return new PagedResult<LegalSource>(items, page, pageSize, totalCount);
    }

    /// <summary>Returns one page of published sources for the library.</summary>
    public async Task<PagedResult<LegalSource>> ListPublishedAsync(
        Jurisdiction? jurisdiction,
        LegalSourceType? sourceType,
        string? language,
        string? search,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);

        var (page, pageSize) = pageRequest.Normalize();
        var filter = new PublishedSourceFilter(
            jurisdiction,
            sourceType,
            string.IsNullOrWhiteSpace(language) ? null : language.Trim().ToLowerInvariant(),
            string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
            (page - 1) * pageSize,
            pageSize);

        var (items, totalCount) = await library.ListPublishedAsync(filter, cancellationToken);
        return new PagedResult<LegalSource>(items, page, pageSize, totalCount);
    }

    /// <summary>Returns a published source with versions and articles.</summary>
    public async Task<LegalSource> GetPublishedSourceAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await library.FindSourceAsync(id, cancellationToken);

        if (source is null || source.Status != LegalSourceStatus.Published)
        {
            throw new NotFoundException("Legal source", id);
        }

        return source;
    }

    /// <summary>Searches published and indexed articles.</summary>
    public async Task<PagedResult<LegalArticle>> SearchAsync(
        string query,
        Jurisdiction? jurisdiction,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);

        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ValidationException("q", "A search query is required.");
        }

        var (page, pageSize) = pageRequest.Normalize();
        var (items, totalCount) = await library.SearchPublishedArticlesAsync(
            query.Trim(),
            jurisdiction,
            (page - 1) * pageSize,
            pageSize,
            cancellationToken);

        return new PagedResult<LegalArticle>(items, page, pageSize, totalCount);
    }

    private async Task EnsureReferenceAvailableAsync(
        LegalSourceMetadataInput input,
        Guid? excludeSourceId,
        CancellationToken cancellationToken)
    {
        var exists = await library.ReferenceExistsAsync(
            input.Jurisdiction,
            input.SourceType,
            input.ReferenceNumber.Trim(),
            excludeSourceId,
            cancellationToken);

        if (exists)
        {
            throw new ConflictException("A source with this reference number already exists for this jurisdiction and type.");
        }
    }

    private Guid RequireActor() =>
        currentUser.UserId ?? throw new DomainException("The access token has no valid user identifier.");

    private Task RecordAsync(string action, LegalSource source, CancellationToken cancellationToken) =>
        auditTrail.RecordAsync(
            action,
            "legal_source",
            source.Id.ToString(),
            currentUser.UserId,
            new { status = source.Status.ToString(), indexStatus = source.IndexStatus.ToString() },
            cancellationToken);
}
