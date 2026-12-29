using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// Official legal source of the federal or Oromia jurisdiction: a proclamation,
/// regulation, directive, guideline, the constitution or another official source.
/// The source moves through draft, review, verification, publication, withdrawal
/// and repeal. Only published sources are visible in the library and research.
/// </summary>
public sealed class LegalSource : Entity
{
    private LegalSource()
    {
    }

    private LegalSource(
        string title,
        Jurisdiction jurisdiction,
        LegalSourceType sourceType,
        string referenceNumber,
        string issuingBody,
        string languageCode,
        string? summary,
        DateOnly? publicationDate,
        DateOnly? effectiveDate)
    {
        Title = title;
        Jurisdiction = jurisdiction;
        SourceType = sourceType;
        ReferenceNumber = referenceNumber;
        IssuingBody = issuingBody;
        LanguageCode = languageCode;
        Summary = summary;
        PublicationDate = publicationDate;
        EffectiveDate = effectiveDate;
        Status = LegalSourceStatus.Draft;
        IndexStatus = LegalIndexStatus.NotIndexed;
    }

    /// <summary>Gets the source title.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Gets the jurisdiction: federal or Oromia.</summary>
    public Jurisdiction Jurisdiction { get; private set; }

    /// <summary>Gets the kind of source.</summary>
    public LegalSourceType SourceType { get; private set; }

    /// <summary>Gets the official reference number. Unique per jurisdiction and type.</summary>
    public string ReferenceNumber { get; private set; } = string.Empty;

    /// <summary>Gets the body that issued the source.</summary>
    public string IssuingBody { get; private set; } = string.Empty;

    /// <summary>Gets the language code: <c>en</c>, <c>am</c> or <c>om</c>.</summary>
    public string LanguageCode { get; private set; } = "en";

    /// <summary>Gets the optional summary.</summary>
    public string? Summary { get; private set; }

    /// <summary>Gets the optional publication date.</summary>
    public DateOnly? PublicationDate { get; private set; }

    /// <summary>Gets the optional date the source takes effect.</summary>
    public DateOnly? EffectiveDate { get; private set; }

    /// <summary>Gets the lifecycle status.</summary>
    public LegalSourceStatus Status { get; private set; }

    /// <summary>Gets the research indexing status.</summary>
    public LegalIndexStatus IndexStatus { get; private set; }

    /// <summary>Gets when an administrator verified the source.</summary>
    public DateTimeOffset? VerifiedAt { get; private set; }

    /// <summary>Gets the administrator who verified the source.</summary>
    public Guid? VerifiedByProfileId { get; private set; }

    /// <summary>Gets when the source was published.</summary>
    public DateTimeOffset? PublishedAt { get; private set; }

    /// <summary>Gets the administrator who published the source.</summary>
    public Guid? PublishedByProfileId { get; private set; }

    /// <summary>Gets when the source was last withdrawn.</summary>
    public DateTimeOffset? WithdrawnAt { get; private set; }

    /// <summary>Gets when the source was repealed.</summary>
    public DateTimeOffset? RepealedAt { get; private set; }

    /// <summary>Gets when the source was indexed for research.</summary>
    public DateTimeOffset? IndexedAt { get; private set; }

    /// <summary>Gets the reason when indexing failed.</summary>
    public string? IndexNote { get; private set; }

    /// <summary>Gets the versions of the source.</summary>
    public List<LegalSourceVersion> Versions { get; private set; } = [];

    /// <summary>Creates a draft source.</summary>
    public static LegalSource CreateDraft(
        string title,
        Jurisdiction jurisdiction,
        LegalSourceType sourceType,
        string referenceNumber,
        string issuingBody,
        string languageCode,
        string? summary,
        DateOnly? publicationDate,
        DateOnly? effectiveDate)
    {
        var language = NormalizeLanguageCode(languageCode);
        var normalizedSummary = OptionalText(summary, 4000, "A summary cannot be longer than 4000 characters.");
        ValidateDates(publicationDate, effectiveDate);

        return new LegalSource(
            RequireText(title, 300, "A source title is required."),
            jurisdiction,
            sourceType,
            RequireText(referenceNumber, 100, "A reference number is required."),
            RequireText(issuingBody, 200, "An issuing body is required."),
            language,
            normalizedSummary,
            publicationDate,
            effectiveDate);
    }

    /// <summary>Changes the metadata. Allowed only while draft or withdrawn.</summary>
    public void UpdateMetadata(
        string title,
        Jurisdiction jurisdiction,
        LegalSourceType sourceType,
        string referenceNumber,
        string issuingBody,
        string languageCode,
        string? summary,
        DateOnly? publicationDate,
        DateOnly? effectiveDate)
    {
        EnsureEditable();

        var language = NormalizeLanguageCode(languageCode);
        var normalizedSummary = OptionalText(summary, 4000, "A summary cannot be longer than 4000 characters.");
        ValidateDates(publicationDate, effectiveDate);

        Title = RequireText(title, 300, "A source title is required.");
        Jurisdiction = jurisdiction;
        SourceType = sourceType;
        ReferenceNumber = RequireText(referenceNumber, 100, "A reference number is required.");
        IssuingBody = RequireText(issuingBody, 200, "An issuing body is required.");
        LanguageCode = language;
        Summary = normalizedSummary;
        PublicationDate = publicationDate;
        EffectiveDate = effectiveDate;
    }

    /// <summary>Adds a new version with articles. Allowed only while draft or withdrawn.</summary>
    public LegalSourceVersion AddVersion(
        string? changeNote,
        DateOnly? effectiveFrom,
        IEnumerable<LegalArticleDraft> articles)
    {
        EnsureEditable();

        var nextVersionNumber = Versions.Count == 0 ? 1 : Versions.Max(version => version.VersionNumber) + 1;
        var version = LegalSourceVersion.Create(Id, nextVersionNumber, changeNote, effectiveFrom, articles);
        Versions.Add(version);
        return version;
    }

    /// <summary>Submits the source for verification. Needs at least one version with articles.</summary>
    public void SubmitForReview()
    {
        if (Status is not (LegalSourceStatus.Draft or LegalSourceStatus.Withdrawn))
        {
            throw new DomainException("Only a draft or withdrawn source can be submitted for review.");
        }

        if (!Versions.Any(version => version.Articles.Count > 0))
        {
            throw new DomainException("A source needs a version with articles before review.");
        }

        Status = LegalSourceStatus.InReview;
        VerifiedAt = null;
        VerifiedByProfileId = null;
    }

    /// <summary>Verifies a source that is in review.</summary>
    public void Verify(Guid reviewerProfileId, DateTimeOffset at)
    {
        RequireActor(reviewerProfileId);

        if (Status != LegalSourceStatus.InReview)
        {
            throw new DomainException("Only a source in review can be verified.");
        }

        Status = LegalSourceStatus.Verified;
        VerifiedAt = at;
        VerifiedByProfileId = reviewerProfileId;
    }

    /// <summary>Publishes a verified source and queues it for research indexing.</summary>
    public void Publish(Guid actorProfileId, DateTimeOffset at)
    {
        RequireActor(actorProfileId);

        if (Status != LegalSourceStatus.Verified)
        {
            throw new DomainException("Only a verified source can be published.");
        }

        Status = LegalSourceStatus.Published;
        PublishedAt = at;
        PublishedByProfileId = actorProfileId;
        WithdrawnAt = null;
        IndexStatus = LegalIndexStatus.Pending;
        IndexedAt = null;
        IndexNote = null;
    }

    /// <summary>Withdraws a published source from the library and the research index.</summary>
    public void Withdraw(DateTimeOffset at)
    {
        if (Status != LegalSourceStatus.Published)
        {
            throw new DomainException("Only a published source can be withdrawn.");
        }

        Status = LegalSourceStatus.Withdrawn;
        WithdrawnAt = at;
        IndexStatus = LegalIndexStatus.NotIndexed;
        IndexedAt = null;
        IndexNote = null;
    }

    /// <summary>Marks a published or withdrawn source as repealed. This is final.</summary>
    public void Repeal(DateTimeOffset at)
    {
        if (Status is not (LegalSourceStatus.Published or LegalSourceStatus.Withdrawn))
        {
            throw new DomainException("Only a published or withdrawn source can be repealed.");
        }

        Status = LegalSourceStatus.Repealed;
        RepealedAt = at;
        IndexStatus = LegalIndexStatus.NotIndexed;
        IndexedAt = null;
        IndexNote = null;
    }

    /// <summary>Marks a published source as indexed for research.</summary>
    public void MarkIndexed(DateTimeOffset at)
    {
        if (Status != LegalSourceStatus.Published)
        {
            throw new DomainException("Only a published source can be indexed.");
        }

        IndexStatus = LegalIndexStatus.Indexed;
        IndexedAt = at;
        IndexNote = null;
    }

    /// <summary>Marks indexing of a published source as failed.</summary>
    public void MarkIndexFailed(string note, DateTimeOffset at)
    {
        if (Status != LegalSourceStatus.Published)
        {
            throw new DomainException("Only a published source can be indexed.");
        }

        var reason = RequireText(note, 500, "An indexing failure note is required.");
        IndexStatus = LegalIndexStatus.Failed;
        IndexedAt = null;
        IndexNote = reason;
    }

    private void EnsureEditable()
    {
        if (Status is not (LegalSourceStatus.Draft or LegalSourceStatus.Withdrawn))
        {
            throw new DomainException("A source can be changed only while it is a draft or withdrawn.");
        }
    }

    private static void RequireActor(Guid actorProfileId)
    {
        if (actorProfileId == Guid.Empty)
        {
            throw new DomainException("This action needs an administrator identifier.");
        }
    }

    private static void ValidateDates(DateOnly? publicationDate, DateOnly? effectiveDate)
    {
        if (publicationDate is not null && effectiveDate is not null && effectiveDate < publicationDate)
        {
            throw new DomainException("The effective date cannot be before the publication date.");
        }
    }

    private static string NormalizeLanguageCode(string? languageCode)
    {
        var code = RequireText(languageCode, 8, "A language code is required.").ToLowerInvariant();

        if (code.Length < 2 || !code.All(char.IsLetter))
        {
            throw new DomainException("A language code must contain letters only, for example en, am or om.");
        }

        return code;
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

    private static string? OptionalText(string? value, int maxLength, string message)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException(message);
        }

        return trimmed;
    }
}
