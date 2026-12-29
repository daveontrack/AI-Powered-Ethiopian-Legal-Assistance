using System.ComponentModel.DataAnnotations;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.API.Controllers;

/// <summary>Body for creating or updating legal source metadata.</summary>
public sealed class LegalSourceMetadataRequest
{
    /// <summary>Gets the source title.</summary>
    [Required]
    [StringLength(300, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction: <c>federal</c> or <c>oromia</c>.</summary>
    [Required]
    public Jurisdiction? Jurisdiction { get; init; }

    /// <summary>Gets the kind of source: constitution, proclamation, regulation, directive, guideline or other.</summary>
    [Required]
    public LegalSourceType? SourceType { get; init; }

    /// <summary>Gets the official reference number.</summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string ReferenceNumber { get; init; } = string.Empty;

    /// <summary>Gets the body that issued the source.</summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string IssuingBody { get; init; } = string.Empty;

    /// <summary>Gets the language code, for example <c>en</c>, <c>am</c> or <c>om</c>.</summary>
    [Required]
    [StringLength(8, MinimumLength = 2)]
    public string LanguageCode { get; init; } = "en";

    /// <summary>Gets the optional summary.</summary>
    [StringLength(4000)]
    public string? Summary { get; init; }

    /// <summary>Gets the optional publication date.</summary>
    public DateOnly? PublicationDate { get; init; }

    /// <summary>Gets the optional effective date.</summary>
    public DateOnly? EffectiveDate { get; init; }
}

/// <summary>Body for adding one article to a source version.</summary>
public sealed class LegalArticleRequest
{
    /// <summary>Gets the article number, for example <c>Article 5</c>.</summary>
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string ArticleNumber { get; init; } = string.Empty;

    /// <summary>Gets the optional article heading.</summary>
    [StringLength(300)]
    public string? Heading { get; init; }

    /// <summary>Gets the article text.</summary>
    [Required]
    [StringLength(100_000, MinimumLength = 1)]
    public string Content { get; init; } = string.Empty;

    /// <summary>Gets the 1-based order inside the version.</summary>
    [Range(1, int.MaxValue)]
    public int Sequence { get; init; }
}

/// <summary>Body for adding a new source version.</summary>
public sealed class AddLegalSourceVersionRequest
{
    /// <summary>Gets the optional note that describes what changed in this version.</summary>
    [StringLength(1000)]
    public string? ChangeNote { get; init; }

    /// <summary>Gets the optional date from which this version applies.</summary>
    public DateOnly? EffectiveFrom { get; init; }

    /// <summary>Gets the articles of the version. At least one is required.</summary>
    [Required]
    [MinLength(1)]
    public List<LegalArticleRequest> Articles { get; init; } = [];
}
