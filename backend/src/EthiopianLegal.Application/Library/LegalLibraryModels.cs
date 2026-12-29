using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Library;

/// <summary>Metadata input for creating or updating a legal source.</summary>
public sealed record LegalSourceMetadataInput(
    string Title,
    Jurisdiction Jurisdiction,
    LegalSourceType SourceType,
    string ReferenceNumber,
    string IssuingBody,
    string LanguageCode,
    string? Summary,
    DateOnly? PublicationDate,
    DateOnly? EffectiveDate);

/// <summary>Input for one article when a source version is added.</summary>
public sealed record LegalArticleInput(string ArticleNumber, string? Heading, string Content, int Sequence);

/// <summary>Input for a new source version.</summary>
public sealed record AddLegalSourceVersionInput(
    string? ChangeNote,
    DateOnly? EffectiveFrom,
    IReadOnlyList<LegalArticleInput> Articles);

/// <summary>Admin list filter for legal sources.</summary>
public sealed record LegalSourceListFilter(
    LegalSourceStatus? Status,
    Jurisdiction? Jurisdiction,
    LegalSourceType? SourceType,
    string? Search,
    int Skip,
    int Take);

/// <summary>Public library list filter. Only published sources match.</summary>
public sealed record PublishedSourceFilter(
    Jurisdiction? Jurisdiction,
    LegalSourceType? SourceType,
    string? Language,
    string? Search,
    int Skip,
    int Take);
