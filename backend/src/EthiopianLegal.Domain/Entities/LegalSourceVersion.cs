using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// One version of a legal source. A version owns the articles of the source at that point in time.
/// </summary>
public sealed class LegalSourceVersion : Entity
{
    private LegalSourceVersion()
    {
    }

    private LegalSourceVersion(
        Guid sourceId,
        int versionNumber,
        string? changeNote,
        DateOnly? effectiveFrom,
        IReadOnlyList<LegalArticleDraft> articles)
    {
        SourceId = sourceId;
        VersionNumber = versionNumber;
        ChangeNote = changeNote;
        EffectiveFrom = effectiveFrom;
        Articles = articles
            .Select(article => new LegalArticle(Id, article.ArticleNumber, article.Heading, article.Content, article.Sequence))
            .ToList();
    }

    /// <summary>Gets the source identifier.</summary>
    public Guid SourceId { get; private set; }

    /// <summary>Gets the source.</summary>
    public LegalSource? Source { get; private set; }

    /// <summary>Gets the 1-based version number inside the source.</summary>
    public int VersionNumber { get; private set; }

    /// <summary>Gets the optional note that describes what changed in this version.</summary>
    public string? ChangeNote { get; private set; }

    /// <summary>Gets the optional date from which this version applies.</summary>
    public DateOnly? EffectiveFrom { get; private set; }

    /// <summary>Gets the articles of this version.</summary>
    public List<LegalArticle> Articles { get; private set; } = [];

    internal static LegalSourceVersion Create(
        Guid sourceId,
        int versionNumber,
        string? changeNote,
        DateOnly? effectiveFrom,
        IEnumerable<LegalArticleDraft> articles)
    {
        ArgumentNullException.ThrowIfNull(articles);

        if (sourceId == Guid.Empty)
        {
            throw new DomainException("A source version needs a source.");
        }

        if (versionNumber < 1)
        {
            throw new DomainException("A source version number must be at least 1.");
        }

        var note = changeNote?.Trim();
        if (note is { Length: > 1000 })
        {
            throw new DomainException("A change note cannot be longer than 1000 characters.");
        }

        var drafts = articles.ToList();
        if (drafts.Count == 0)
        {
            throw new DomainException("A source version needs at least one article.");
        }

        var normalized = new List<LegalArticleDraft>(drafts.Count);
        foreach (var draft in drafts)
        {
            normalized.Add(NormalizeArticle(draft));
        }

        if (normalized.Select(article => article.ArticleNumber).Distinct(StringComparer.OrdinalIgnoreCase).Count() != normalized.Count)
        {
            throw new DomainException("Article numbers must be unique inside a source version.");
        }

        if (normalized.Select(article => article.Sequence).Distinct().Count() != normalized.Count)
        {
            throw new DomainException("Article sequence numbers must be unique inside a source version.");
        }

        return new LegalSourceVersion(
            sourceId,
            versionNumber,
            string.IsNullOrWhiteSpace(note) ? null : note,
            effectiveFrom,
            normalized);
    }

    private static LegalArticleDraft NormalizeArticle(LegalArticleDraft draft)
    {
        ArgumentNullException.ThrowIfNull(draft);

        var number = RequireText(draft.ArticleNumber, 50, "An article number is required.");
        var content = RequireText(draft.Content, 100_000, "Article text is required.");

        var heading = draft.Heading?.Trim();
        if (heading is { Length: > 300 })
        {
            throw new DomainException("An article heading cannot be longer than 300 characters.");
        }

        if (draft.Sequence < 1)
        {
            throw new DomainException("An article sequence number must be at least 1.");
        }

        return new LegalArticleDraft(number, string.IsNullOrWhiteSpace(heading) ? null : heading, content, draft.Sequence);
    }

    private static string RequireText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(message);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"The value cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }
}
