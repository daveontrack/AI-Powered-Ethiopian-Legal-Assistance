using EthiopianLegal.Domain.Common;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// One article of a legal source version.
/// </summary>
public sealed class LegalArticle : Entity
{
    private LegalArticle()
    {
    }

    internal LegalArticle(Guid versionId, string articleNumber, string? heading, string content, int sequence)
    {
        VersionId = versionId;
        ArticleNumber = articleNumber;
        Heading = heading;
        Content = content;
        Sequence = sequence;
    }

    /// <summary>Gets the source version identifier.</summary>
    public Guid VersionId { get; private set; }

    /// <summary>Gets the source version.</summary>
    public LegalSourceVersion? Version { get; private set; }

    /// <summary>Gets the article number, for example <c>Article 5</c>.</summary>
    public string ArticleNumber { get; private set; } = string.Empty;

    /// <summary>Gets the optional article heading.</summary>
    public string? Heading { get; private set; }

    /// <summary>Gets the article text.</summary>
    public string Content { get; private set; } = string.Empty;

    /// <summary>Gets the 1-based order inside the version.</summary>
    public int Sequence { get; private set; }
}
