using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.UnitTests.Library;

public sealed class LegalSourceTests
{
    private readonly Guid adminId = Guid.NewGuid();
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public void CreateDraft_StartsDraftAndNotIndexed()
    {
        var source = CreateSource();

        Assert.Equal(LegalSourceStatus.Draft, source.Status);
        Assert.Equal(LegalIndexStatus.NotIndexed, source.IndexStatus);
        Assert.Equal("Synthetic Proclamation", source.Title);
        Assert.Equal("en", source.LanguageCode);
        Assert.Empty(source.Versions);
    }

    [Theory]
    [InlineData("", "REF-001", "House of Peoples' Representatives", "A source title is required.")]
    [InlineData("Title", " ", "House of Peoples' Representatives", "A reference number is required.")]
    [InlineData("Title", "REF-001", "", "An issuing body is required.")]
    public void CreateDraft_RequiresMetadata(string title, string referenceNumber, string issuingBody, string message)
    {
        var exception = Assert.Throws<DomainException>(() =>
            LegalSource.CreateDraft(title, Jurisdiction.Federal, LegalSourceType.Proclamation, referenceNumber, issuingBody, "en", null, null, null));

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void CreateDraft_RejectsEffectiveBeforePublication()
    {
        Assert.Throws<DomainException>(() =>
            LegalSource.CreateDraft(
                "Title",
                Jurisdiction.Federal,
                LegalSourceType.Proclamation,
                "REF-001",
                "House",
                "en",
                null,
                new DateOnly(2026, 5, 1),
                new DateOnly(2026, 4, 1)));
    }

    [Theory]
    [InlineData("e1")]
    [InlineData("toolonglang")]
    [InlineData("12")]
    public void CreateDraft_RejectsBadLanguageCode(string language)
    {
        Assert.Throws<DomainException>(() =>
            LegalSource.CreateDraft("Title", Jurisdiction.Federal, LegalSourceType.Proclamation, "REF-001", "House", language, null, null, null));
    }

    [Fact]
    public void AddVersion_IncrementsVersionNumberAndCreatesArticles()
    {
        var source = CreateSource();

        var first = source.AddVersion("First release", null, [Article("Article 1", 1)]);
        var second = source.AddVersion("Amendment", null, [Article("Article 1", 1), Article("Article 2", 2)]);

        Assert.Equal(1, first.VersionNumber);
        Assert.Equal(2, second.VersionNumber);
        Assert.Equal(2, second.Articles.Count);
        Assert.Equal(source.Id, second.SourceId);
        Assert.Equal("Article 1", second.Articles[0].ArticleNumber);
        Assert.Equal("General provision.", second.Articles[0].Content);
    }

    [Fact]
    public void AddVersion_RequiresArticles()
    {
        var source = CreateSource();

        Assert.Throws<DomainException>(() => source.AddVersion(null, null, []));
    }

    [Fact]
    public void AddVersion_RejectsDuplicateArticleNumbers()
    {
        var source = CreateSource();

        Assert.Throws<DomainException>(() =>
            source.AddVersion(null, null, [Article("Article 1", 1), Article("article 1", 2)]));
    }

    [Fact]
    public void AddVersion_RejectsDuplicateSequenceNumbers()
    {
        var source = CreateSource();

        Assert.Throws<DomainException>(() =>
            source.AddVersion(null, null, [Article("Article 1", 1), Article("Article 2", 1)]));
    }

    [Fact]
    public void SubmitForReview_RequiresVersionWithArticles()
    {
        var source = CreateSource();

        Assert.Throws<DomainException>(() => source.SubmitForReview());
    }

    [Fact]
    public void Lifecycle_VerifyPublishIndexWithdrawRepublish()
    {
        var source = CreateSource();
        source.AddVersion(null, null, [Article("Article 1", 1)]);

        source.SubmitForReview();
        Assert.Equal(LegalSourceStatus.InReview, source.Status);
        Assert.Throws<DomainException>(() => source.Publish(adminId, Now));

        source.Verify(adminId, Now);
        Assert.Equal(LegalSourceStatus.Verified, source.Status);
        Assert.Equal(adminId, source.VerifiedByProfileId);
        Assert.Equal(Now, source.VerifiedAt);

        source.Publish(adminId, Now.AddHours(1));
        Assert.Equal(LegalSourceStatus.Published, source.Status);
        Assert.Equal(LegalIndexStatus.Pending, source.IndexStatus);
        Assert.Equal(adminId, source.PublishedByProfileId);
        Assert.Equal(Now.AddHours(1), source.PublishedAt);

        source.MarkIndexed(Now.AddHours(2));
        Assert.Equal(LegalIndexStatus.Indexed, source.IndexStatus);
        Assert.Equal(Now.AddHours(2), source.IndexedAt);

        source.Withdraw(Now.AddHours(3));
        Assert.Equal(LegalSourceStatus.Withdrawn, source.Status);
        Assert.Equal(LegalIndexStatus.NotIndexed, source.IndexStatus);
        Assert.Null(source.IndexedAt);

        source.SubmitForReview();
        Assert.Equal(LegalSourceStatus.InReview, source.Status);
        Assert.Null(source.VerifiedAt);
        source.Verify(adminId, Now.AddHours(4));
        source.Publish(adminId, Now.AddHours(5));
        Assert.Equal(LegalSourceStatus.Published, source.Status);
    }

    [Fact]
    public void PublishedSource_CannotChangeMetadataOrAddVersion()
    {
        var source = PublishSource();

        Assert.Throws<DomainException>(() => source.UpdateMetadata(
            "Changed", Jurisdiction.Federal, LegalSourceType.Proclamation, "REF-001", "House", "en", null, null, null));
        Assert.Throws<DomainException>(() => source.AddVersion(null, null, [Article("Article 1", 1)]));
    }

    [Fact]
    public void Repeal_IsFinalAndRequiresPublishedOrWithdrawn()
    {
        var draft = CreateSource();
        Assert.Throws<DomainException>(() => draft.Repeal(Now));

        var published = PublishSource();
        published.Repeal(Now);
        Assert.Equal(LegalSourceStatus.Repealed, published.Status);
        Assert.Equal(Now, published.RepealedAt);
        Assert.Equal(LegalIndexStatus.NotIndexed, published.IndexStatus);

        Assert.Throws<DomainException>(() => published.SubmitForReview());
    }

    [Fact]
    public void MarkIndexed_RequiresPublishedSource()
    {
        var draft = CreateSource();

        Assert.Throws<DomainException>(() => draft.MarkIndexed(Now));
    }

    private LegalSource PublishSource()
    {
        var source = CreateSource();
        source.AddVersion(null, null, [Article("Article 1", 1)]);
        source.SubmitForReview();
        source.Verify(adminId, Now);
        source.Publish(adminId, Now);
        return source;
    }

    private static LegalSource CreateSource() =>
        LegalSource.CreateDraft(
            "Synthetic Proclamation",
            Jurisdiction.Federal,
            LegalSourceType.Proclamation,
            "REF-001",
            "House of Peoples' Representatives",
            "EN",
            "A synthetic source for tests.",
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 1));

    private static LegalArticleDraft Article(string number, int sequence) =>
        new(number, null, "General provision.", sequence);
}
