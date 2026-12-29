using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Application.Library;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.UnitTests.Library;

public sealed class LegalLibraryServiceTests
{
    private readonly Guid adminId = Guid.NewGuid();
    private readonly DateTimeOffset now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly FakeCurrentUser currentUser = new();
    private readonly FakeLibraryRepository repository = new();
    private readonly FakeAuditWriter auditWriter = new();

    public LegalLibraryServiceTests()
    {
        currentUser.UserId = adminId;
        currentUser.Role = "admin";
    }

    [Fact]
    public async Task CreateSource_CreatesDraftAndAudit()
    {
        var service = CreateService();

        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        Assert.Equal(LegalSourceStatus.Draft, source.Status);
        Assert.Equal("REF-" + "001", source.ReferenceNumber);
        Assert.Equal(1, repository.SaveCount);
        Assert.Equal("library.source-created", auditWriter.Actions.Single());
    }

    [Fact]
    public async Task CreateSource_DuplicateReference_ThrowsConflict()
    {
        var service = CreateService();
        await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UpdateMetadata_KeepsSameReferenceAllowed()
    {
        var service = CreateService();
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        var updated = await service.UpdateMetadataAsync(
            source.Id,
            CreateInput(title: "Renamed Proclamation"),
            TestContext.Current.CancellationToken);

        Assert.Equal("Renamed Proclamation", updated.Title);
        Assert.Equal("library.source-updated", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task UpdateMetadata_ConflictWithOtherSourceReference()
    {
        var service = CreateService();
        await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);
        var other = await service.CreateSourceAsync(CreateInput(referenceNumber: "REF-002"), TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.UpdateMetadataAsync(other.Id, CreateInput(referenceNumber: "REF-001"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task AddVersion_AddsVersionAndAudit()
    {
        var service = CreateService();
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        var updated = await service.AddVersionAsync(source.Id, CreateVersionInput(), TestContext.Current.CancellationToken);

        Assert.Single(updated.Versions);
        Assert.Equal("library.source-version-added", auditWriter.Actions.Last());
    }

    [Fact]
    public async Task Flow_SubmitVerifyPublishIndex_RecordsAuditsAndIndexes()
    {
        var service = CreateService();
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);
        await service.AddVersionAsync(source.Id, CreateVersionInput(), TestContext.Current.CancellationToken);

        await service.SubmitForReviewAsync(source.Id, TestContext.Current.CancellationToken);
        var verified = await service.VerifyAsync(source.Id, TestContext.Current.CancellationToken);
        Assert.Equal(adminId, verified.VerifiedByProfileId);

        var published = await service.PublishAsync(source.Id, TestContext.Current.CancellationToken);
        Assert.Equal(LegalIndexStatus.Pending, published.IndexStatus);

        var indexed = await service.IndexAsync(source.Id, TestContext.Current.CancellationToken);
        Assert.Equal(LegalIndexStatus.Indexed, indexed.IndexStatus);
        Assert.Equal(now, indexed.IndexedAt);
        Assert.Equal(
            ["library.source-created", "library.source-version-added", "library.source-submitted", "library.source-verified", "library.source-published", "library.source-indexed"],
            auditWriter.Actions);
    }

    [Fact]
    public async Task Index_OnDraft_ThrowsDomainException()
    {
        var service = CreateService();
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<DomainException>(() =>
            service.IndexAsync(source.Id, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task WithdrawAndRepeal_RecordAudits()
    {
        var service = CreateService();
        var source = await PublishAsync(service);

        var withdrawn = await service.WithdrawAsync(source.Id, TestContext.Current.CancellationToken);
        Assert.Equal(LegalSourceStatus.Withdrawn, withdrawn.Status);

        var repealed = await service.RepealAsync(source.Id, TestContext.Current.CancellationToken);
        Assert.Equal(LegalSourceStatus.Repealed, repealed.Status);
        Assert.Equal(["library.source-withdrawn", "library.source-repealed"], auditWriter.Actions.TakeLast(2));
    }

    [Fact]
    public async Task GetSource_Missing_ThrowsNotFound()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetSourceAsync(Guid.NewGuid(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetPublishedSource_Draft_ThrowsNotFound()
    {
        var service = CreateService();
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            service.GetPublishedSourceAsync(source.Id, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ListSources_NormalizesPaging()
    {
        var service = CreateService();
        await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);

        var page = await service.ListSourcesAsync(
            null,
            null,
            null,
            null,
            new PageRequest { Page = 0, PageSize = 500 },
            TestContext.Current.CancellationToken);

        Assert.Equal(1, page.TotalCount);
        Assert.Equal(1, page.Page);
        Assert.Equal(PageRequest.DefaultPageSize, page.PageSize);
    }

    [Fact]
    public async Task Search_EmptyQuery_ThrowsValidationException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.SearchAsync(" ", null, new PageRequest(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Search_PublishedIndexed_ReturnsMatches()
    {
        var service = CreateService();
        await PublishAsync(service, index: true);

        var result = await service.SearchAsync("tenancy", null, new PageRequest(), TestContext.Current.CancellationToken);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Items);
    }

    private async Task<LegalSource> PublishAsync(LegalLibraryService service, bool index = false)
    {
        var source = await service.CreateSourceAsync(CreateInput(), TestContext.Current.CancellationToken);
        await service.AddVersionAsync(source.Id, CreateVersionInput(), TestContext.Current.CancellationToken);
        await service.SubmitForReviewAsync(source.Id, TestContext.Current.CancellationToken);
        await service.VerifyAsync(source.Id, TestContext.Current.CancellationToken);
        await service.PublishAsync(source.Id, TestContext.Current.CancellationToken);

        if (index)
        {
            await service.IndexAsync(source.Id, TestContext.Current.CancellationToken);
        }

        return source;
    }

    private static LegalSourceMetadataInput CreateInput(
        string title = "Synthetic Proclamation",
        string referenceNumber = "REF-001") =>
        new(
            title,
            Jurisdiction.Federal,
            LegalSourceType.Proclamation,
            referenceNumber,
            "House of Peoples' Representatives",
            "en",
            "A synthetic source for tests.",
            new DateOnly(2026, 1, 1),
            new DateOnly(2026, 2, 1));

    private static AddLegalSourceVersionInput CreateVersionInput() =>
        new(null, null, [new LegalArticleInput("Article 1", "Scope", "This text covers tenancy disputes.", 1)]);

    private LegalLibraryService CreateService() =>
        new(currentUser, repository, auditWriter, new FixedClock(now));

    private sealed class FixedClock(DateTimeOffset utcNow) : IClock
    {
        public DateTimeOffset UtcNow { get; } = utcNow;
    }

    private sealed class FakeCurrentUser : ICurrentUser
    {
        public Guid? UserId { get; set; }

        public bool IsAuthenticated => UserId is not null;

        public string? Email { get; set; }

        public string? DisplayName { get; set; }

        public string Role { get; set; } = "public";
    }

    private sealed class FakeLibraryRepository : ILegalLibraryRepository
    {
        public List<LegalSource> Sources { get; } = [];

        public int SaveCount { get; private set; }

        public Task<LegalSource?> FindSourceAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(Sources.SingleOrDefault(source => source.Id == id));

        public Task<bool> ReferenceExistsAsync(
            Jurisdiction jurisdiction,
            LegalSourceType sourceType,
            string referenceNumber,
            Guid? excludeSourceId,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(Sources.Any(source =>
                source.Jurisdiction == jurisdiction &&
                source.SourceType == sourceType &&
                string.Equals(source.ReferenceNumber, referenceNumber, StringComparison.OrdinalIgnoreCase) &&
                (excludeSourceId is null || source.Id != excludeSourceId)));

        public Task AddSourceAsync(LegalSource source, CancellationToken cancellationToken = default)
        {
            Sources.Add(source);
            return Task.CompletedTask;
        }

        public Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListSourcesAsync(
            LegalSourceListFilter filter,
            CancellationToken cancellationToken = default)
        {
            var filtered = Sources
                .Where(source => filter.Status is null || source.Status == filter.Status)
                .ToList();

            return Task.FromResult<(IReadOnlyList<LegalSource>, int)>(
                (filtered.Skip(filter.Skip).Take(filter.Take).ToList(), filtered.Count));
        }

        public Task<(IReadOnlyList<LegalSource> Items, int TotalCount)> ListPublishedAsync(
            PublishedSourceFilter filter,
            CancellationToken cancellationToken = default)
        {
            var filtered = Sources
                .Where(source => source.Status == LegalSourceStatus.Published)
                .ToList();

            return Task.FromResult<(IReadOnlyList<LegalSource>, int)>(
                (filtered.Skip(filter.Skip).Take(filter.Take).ToList(), filtered.Count));
        }

        public Task<(IReadOnlyList<LegalArticle> Items, int TotalCount)> SearchPublishedArticlesAsync(
            string query,
            Jurisdiction? jurisdiction,
            int skip,
            int take,
            CancellationToken cancellationToken = default)
        {
            var term = query.ToLowerInvariant();

            var matches = Sources
                .Where(source => source.Status == LegalSourceStatus.Published && source.IndexStatus == LegalIndexStatus.Indexed)
                .SelectMany(source => source.Versions)
                .SelectMany(version => version.Articles)
                .Where(article => article.Content.ToLowerInvariant().Contains(term))
                .ToList();

            return Task.FromResult<(IReadOnlyList<LegalArticle>, int)>(
                (matches.Skip(skip).Take(take).ToList(), matches.Count));
        }

        public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SaveCount++;
            return Task.CompletedTask;
        }

        public Task AttachNewVersionAsync(LegalSourceVersion version, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class FakeAuditWriter : IAuditWriter
    {
        public List<string> Actions { get; } = [];

        public Task RecordAsync(
            string action,
            string? resourceType,
            string? resourceId,
            Guid? actorId,
            object? details = null,
            CancellationToken cancellationToken = default)
        {
            Actions.Add(action);
            return Task.CompletedTask;
        }
    }
}
