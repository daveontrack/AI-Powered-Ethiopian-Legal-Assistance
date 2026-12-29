using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence.Conversions;

namespace EthiopianLegal.API.Controllers;

/// <summary>Summary of a legal source for list endpoints.</summary>
public sealed record LegalSourceSummaryResponse(
    Guid Id,
    string Title,
    string Jurisdiction,
    string SourceType,
    string ReferenceNumber,
    string IssuingBody,
    string LanguageCode,
    string? Summary,
    DateOnly? PublicationDate,
    DateOnly? EffectiveDate,
    string Status,
    string IndexStatus,
    DateTimeOffset? VerifiedAt,
    DateTimeOffset? PublishedAt,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    /// <summary>Builds the response from a domain entity.</summary>
    public static LegalSourceSummaryResponse From(LegalSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new LegalSourceSummaryResponse(
            source.Id,
            source.Title,
            EnumText.ToStorage(source.Jurisdiction),
            EnumText.ToStorage(source.SourceType),
            source.ReferenceNumber,
            source.IssuingBody,
            source.LanguageCode,
            source.Summary,
            source.PublicationDate,
            source.EffectiveDate,
            EnumText.ToStorage(source.Status),
            EnumText.ToStorage(source.IndexStatus),
            source.VerifiedAt,
            source.PublishedAt,
            source.CreatedAt,
            source.UpdatedAt);
    }
}

/// <summary>One article of a source version.</summary>
public sealed record LegalArticleResponse(
    Guid Id,
    string ArticleNumber,
    string? Heading,
    string Content,
    int Sequence)
{
    /// <summary>Builds the response from a domain entity.</summary>
    public static LegalArticleResponse From(LegalArticle article)
    {
        ArgumentNullException.ThrowIfNull(article);

        return new LegalArticleResponse(
            article.Id,
            article.ArticleNumber,
            article.Heading,
            article.Content,
            article.Sequence);
    }
}

/// <summary>One version of a legal source with its articles.</summary>
public sealed record LegalSourceVersionResponse(
    Guid Id,
    int VersionNumber,
    string? ChangeNote,
    DateOnly? EffectiveFrom,
    DateTimeOffset CreatedAt,
    IReadOnlyList<LegalArticleResponse> Articles);

/// <summary>Full detail of a legal source with versions and articles.</summary>
public sealed record LegalSourceDetailResponse(
    Guid Id,
    string Title,
    string Jurisdiction,
    string SourceType,
    string ReferenceNumber,
    string IssuingBody,
    string LanguageCode,
    string? Summary,
    DateOnly? PublicationDate,
    DateOnly? EffectiveDate,
    string Status,
    string IndexStatus,
    Guid? VerifiedByProfileId,
    DateTimeOffset? VerifiedAt,
    Guid? PublishedByProfileId,
    DateTimeOffset? PublishedAt,
    DateTimeOffset? WithdrawnAt,
    DateTimeOffset? RepealedAt,
    DateTimeOffset? IndexedAt,
    string? IndexNote,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    IReadOnlyList<LegalSourceVersionResponse> Versions)
{
    /// <summary>Builds the response from a domain entity with loaded versions and articles.</summary>
    public static LegalSourceDetailResponse From(LegalSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var versions = source.Versions
            .OrderBy(version => version.VersionNumber)
            .Select(version => new LegalSourceVersionResponse(
                version.Id,
                version.VersionNumber,
                version.ChangeNote,
                version.EffectiveFrom,
                version.CreatedAt,
                version.Articles
                    .OrderBy(article => article.Sequence)
                    .Select(LegalArticleResponse.From)
                    .ToList()))
            .ToList();

        return new LegalSourceDetailResponse(
            source.Id,
            source.Title,
            EnumText.ToStorage(source.Jurisdiction),
            EnumText.ToStorage(source.SourceType),
            source.ReferenceNumber,
            source.IssuingBody,
            source.LanguageCode,
            source.Summary,
            source.PublicationDate,
            source.EffectiveDate,
            EnumText.ToStorage(source.Status),
            EnumText.ToStorage(source.IndexStatus),
            source.VerifiedByProfileId,
            source.VerifiedAt,
            source.PublishedByProfileId,
            source.PublishedAt,
            source.WithdrawnAt,
            source.RepealedAt,
            source.IndexedAt,
            source.IndexNote,
            source.CreatedAt,
            source.UpdatedAt,
            versions);
    }
}

/// <summary>Research indexing status of a legal source.</summary>
public sealed record LegalIndexingStatusResponse(
    Guid SourceId,
    string IndexStatus,
    DateTimeOffset? IndexedAt,
    string? IndexNote)
{
    /// <summary>Builds the response from a domain entity.</summary>
    public static LegalIndexingStatusResponse From(LegalSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return new LegalIndexingStatusResponse(
            source.Id,
            EnumText.ToStorage(source.IndexStatus),
            source.IndexedAt,
            source.IndexNote);
    }
}

/// <summary>One matching article of a legal research search.</summary>
public sealed record LegalSearchResultResponse(
    Guid SourceId,
    string SourceTitle,
    string ReferenceNumber,
    string Jurisdiction,
    string SourceType,
    string LanguageCode,
    int VersionNumber,
    Guid ArticleId,
    string ArticleNumber,
    string? Heading,
    string Excerpt)
{
    private const int ExcerptLength = 240;

    /// <summary>Builds the response from a domain article with loaded version and source.</summary>
    public static LegalSearchResultResponse From(LegalArticle article)
    {
        ArgumentNullException.ThrowIfNull(article);

        var version = article.Version
            ?? throw new InvalidOperationException("The article version was not loaded.");
        var source = version.Source
            ?? throw new InvalidOperationException("The article source was not loaded.");

        return new LegalSearchResultResponse(
            source.Id,
            source.Title,
            source.ReferenceNumber,
            EnumText.ToStorage(source.Jurisdiction),
            EnumText.ToStorage(source.SourceType),
            source.LanguageCode,
            version.VersionNumber,
            article.Id,
            article.ArticleNumber,
            article.Heading,
            BuildExcerpt(article.Content));
    }

    private static string BuildExcerpt(string content)
    {
        var text = content.Trim();
        return text.Length <= ExcerptLength ? text : text[..ExcerptLength] + "...";
    }
}
