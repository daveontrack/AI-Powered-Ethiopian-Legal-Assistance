using System.Net;
using System.Net.Http.Json;
using EthiopianLegal.API.Controllers;
using EthiopianLegal.Application.Common.Models;
using EthiopianLegal.IntegrationTests.TestSupport;

namespace EthiopianLegal.IntegrationTests;

public sealed class LegalLibraryTests(IdentityApiFactory factory) : IClassFixture<IdentityApiFactory>
{
    private const string AdminPath = "/api/v1/admin/library/sources";
    private const string LibraryPath = "/api/v1/library";

    [Fact]
    public async Task Admin_Flow_PublishIndexAndPublicRead()
    {
        using var admin = CreateAdminClient(out var adminId);
        var marker = "tenancy" + Guid.NewGuid().ToString("N")[..6];
        var reference = "REF-" + Guid.NewGuid().ToString("N")[..8];

        var createResponse = await admin.PostAsJsonAsync(
            AdminPath,
            MetadataBody(reference),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var created = await createResponse.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal("draft", created.Status);
        Assert.Equal("federal", created.Jurisdiction);
        Assert.Equal("proclamation", created.SourceType);
        var id = created.Id;

        var versionResponse = await admin.PostAsJsonAsync(
            $"{AdminPath}/{id}/versions",
            VersionBody(marker),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, versionResponse.StatusCode);
        var versioned = await versionResponse.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Single(versioned!.Versions);
        Assert.Equal(2, versioned.Versions[0].Articles.Count);

        var hiddenDetail = await admin.GetAsync($"{LibraryPath}/sources/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, hiddenDetail.StatusCode);

        var submit = await admin.PostAsync($"{AdminPath}/{id}/submit-review", null, TestContext.Current.CancellationToken);
        var submitted = await submit.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("in_review", submitted?.Status);

        var verify = await admin.PostAsync($"{AdminPath}/{id}/verify", null, TestContext.Current.CancellationToken);
        var verified = await verify.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("verified", verified?.Status);
        Assert.Equal(adminId, verified?.VerifiedByProfileId);

        var publish = await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);
        var published = await publish.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("published", published?.Status);
        Assert.Equal("pending", published?.IndexStatus);

        var publicList = await admin.GetFromJsonAsync<PagedResult<LegalSourceSummaryResponse>>(
            $"{LibraryPath}/sources?search={reference}",
            TestContext.Current.CancellationToken);
        Assert.Contains(publicList!.Items, item => item.Id == id && item.Status == "published");

        var publicDetail = await admin.GetFromJsonAsync<LegalSourceDetailResponse>(
            $"{LibraryPath}/sources/{id}",
            TestContext.Current.CancellationToken);
        Assert.Equal("Synthetic Proclamation", publicDetail?.Title);
        Assert.Single(publicDetail!.Versions);
        Assert.Equal("Article 1", publicDetail.Versions[0].Articles[0].ArticleNumber);

        var searchBeforeIndex = await admin.GetFromJsonAsync<PagedResult<LegalSearchResultResponse>>(
            $"{LibraryPath}/search?q={marker}",
            TestContext.Current.CancellationToken);
        Assert.Equal(0, searchBeforeIndex!.TotalCount);

        var indexResponse = await admin.PostAsync($"{AdminPath}/{id}/index", null, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, indexResponse.StatusCode);
        var indexing = await indexResponse.Content.ReadFromJsonAsync<LegalIndexingStatusResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("indexed", indexing?.IndexStatus);
        Assert.NotNull(indexing?.IndexedAt);

        var indexingStatus = await admin.GetFromJsonAsync<LegalIndexingStatusResponse>(
            $"{AdminPath}/{id}/indexing-status",
            TestContext.Current.CancellationToken);
        Assert.Equal("indexed", indexingStatus?.IndexStatus);

        var searchAfterIndex = await admin.GetFromJsonAsync<PagedResult<LegalSearchResultResponse>>(
            $"{LibraryPath}/search?q={marker}",
            TestContext.Current.CancellationToken);
        Assert.Equal(2, searchAfterIndex!.TotalCount);
        var hit = searchAfterIndex.Items[0];
        Assert.Equal(id, hit.SourceId);
        Assert.Equal("Article 1", hit.ArticleNumber);
        Assert.Equal("federal", hit.Jurisdiction);
        Assert.Equal("en", hit.LanguageCode);
        Assert.Equal(1, hit.VersionNumber);
        Assert.Contains(marker, hit.Excerpt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Admin_UpdateMetadataAndAddSecondVersion()
    {
        using var admin = CreateAdminClient(out _);
        var id = await CreateDraftAsync(admin, "REF-" + Guid.NewGuid().ToString("N")[..8]);
        await AddVersionAsync(admin, id, "first" + Guid.NewGuid().ToString("N")[..4]);

        var updateResponse = await admin.PutAsJsonAsync(
            $"{AdminPath}/{id}",
            MetadataBody("REF-" + Guid.NewGuid().ToString("N")[..8], title: "Renamed Proclamation"),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
        var updated = await updateResponse.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("Renamed Proclamation", updated?.Title);

        var second = await admin.PostAsJsonAsync(
            $"{AdminPath}/{id}/versions",
            VersionBody("second" + Guid.NewGuid().ToString("N")[..4]),
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        var withVersions = await second.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal([1, 2], withVersions!.Versions.Select(version => version.VersionNumber));
    }

    [Fact]
    public async Task Admin_CreateDuplicateReference_Returns409()
    {
        using var admin = CreateAdminClient(out _);
        var reference = "REF-" + Guid.NewGuid().ToString("N")[..8];
        var first = await admin.PostAsJsonAsync(AdminPath, MetadataBody(reference), TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await admin.PostAsJsonAsync(AdminPath, MetadataBody(reference), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
        Assert.Equal("application/problem+json", second.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Admin_ValidationAndBadQuery_Return422()
    {
        using var admin = CreateAdminClient(out _);

        var missingTitle = await admin.PostAsJsonAsync(
            AdminPath,
            new { jurisdiction = "federal", sourceType = "proclamation", referenceNumber = "REF-X", issuingBody = "House", languageCode = "en" },
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingTitle.StatusCode);

        var badStatus = await admin.GetAsync($"{AdminPath}?status=weird", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
    }

    [Fact]
    public async Task Authorization_NonAdminIsForbidden_AnonymousIsUnauthorized()
    {
        using var publicUser = factory.CreateUserClient(Guid.NewGuid(), "public@example.com");
        using var anonymous = factory.CreateClient();

        var forbidden = await publicUser.PostAsJsonAsync(AdminPath, MetadataBody(), TestContext.Current.CancellationToken);
        var unauthorized = await anonymous.PostAsJsonAsync(AdminPath, MetadataBody(), TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    [Fact]
    public async Task Admin_Withdraw_HidesFromPublicAndAllowsRepublish()
    {
        using var admin = CreateAdminClient(out _);
        var id = await CreateDraftAsync(admin, "REF-" + Guid.NewGuid().ToString("N")[..8]);
        await AddVersionAsync(admin, id, "withdraw" + Guid.NewGuid().ToString("N")[..4]);
        await admin.PostAsync($"{AdminPath}/{id}/submit-review", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/verify", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);

        var withdraw = await admin.PostAsync($"{AdminPath}/{id}/withdraw", null, TestContext.Current.CancellationToken);
        var withdrawn = await withdraw.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("withdrawn", withdrawn?.Status);
        Assert.Equal("not_indexed", withdrawn?.IndexStatus);

        var hidden = await admin.GetAsync($"{LibraryPath}/sources/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        await admin.PostAsync($"{AdminPath}/{id}/submit-review", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/verify", null, TestContext.Current.CancellationToken);
        var republish = await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);
        var republished = await republish.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("published", republished?.Status);
        Assert.Equal("pending", republished?.IndexStatus);
    }

    [Fact]
    public async Task Admin_Repeal_IsFinal()
    {
        using var admin = CreateAdminClient(out _);
        var id = await CreateDraftAsync(admin, "REF-" + Guid.NewGuid().ToString("N")[..8]);
        await AddVersionAsync(admin, id, "repeal" + Guid.NewGuid().ToString("N")[..4]);
        await admin.PostAsync($"{AdminPath}/{id}/submit-review", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/verify", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);

        var repeal = await admin.PostAsync($"{AdminPath}/{id}/repeal", null, TestContext.Current.CancellationToken);
        var repealed = await repeal.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("repealed", repealed?.Status);

        var publishAgain = await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.BadRequest, publishAgain.StatusCode);

        var hidden = await admin.GetAsync($"{LibraryPath}/sources/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    [Fact]
    public async Task Admin_IndexDraft_Returns400()
    {
        using var admin = CreateAdminClient(out _);
        var id = await CreateDraftAsync(admin, "REF-" + Guid.NewGuid().ToString("N")[..8]);

        var response = await admin.PostAsync($"{AdminPath}/{id}/index", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MissingSource_Returns404()
    {
        using var admin = CreateAdminClient(out _);

        var adminResponse = await admin.GetAsync($"{AdminPath}/{Guid.NewGuid()}", TestContext.Current.CancellationToken);
        var publicResponse = await admin.GetAsync($"{LibraryPath}/sources/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, adminResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, publicResponse.StatusCode);
    }

    [Fact]
    public async Task Search_Validation_Returns422()
    {
        using var client = factory.CreateClient();

        var missingQuery = await client.GetAsync($"{LibraryPath}/search", TestContext.Current.CancellationToken);
        var badJurisdiction = await client.GetAsync($"{LibraryPath}/search?q=test&jurisdiction=nowhere", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingQuery.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badJurisdiction.StatusCode);
    }

    [Fact]
    public async Task PublicList_FiltersByJurisdictionAndType()
    {
        using var admin = CreateAdminClient(out _);
        var reference = "REF-" + Guid.NewGuid().ToString("N")[..8];
        var id = await CreateDraftAsync(admin, reference, jurisdiction: "oromia", sourceType: "regulation");
        await AddVersionAsync(admin, id, "oromia" + Guid.NewGuid().ToString("N")[..4]);
        await admin.PostAsync($"{AdminPath}/{id}/submit-review", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/verify", null, TestContext.Current.CancellationToken);
        await admin.PostAsync($"{AdminPath}/{id}/publish", null, TestContext.Current.CancellationToken);
        using var anonymous = factory.CreateClient();

        var matching = await anonymous.GetFromJsonAsync<PagedResult<LegalSourceSummaryResponse>>(
            $"{LibraryPath}/sources?jurisdiction=oromia&type=regulation&search={reference}",
            TestContext.Current.CancellationToken);
        var notMatching = await anonymous.GetFromJsonAsync<PagedResult<LegalSourceSummaryResponse>>(
            $"{LibraryPath}/sources?jurisdiction=federal&type=regulation&search={reference}",
            TestContext.Current.CancellationToken);

        Assert.Contains(matching!.Items, item => item.Id == id);
        Assert.Equal(0, notMatching!.TotalCount);
    }

    [Fact]
    public async Task AdminList_FiltersByStatus()
    {
        using var admin = CreateAdminClient(out _);
        var reference = "REF-" + Guid.NewGuid().ToString("N")[..8];
        var id = await CreateDraftAsync(admin, reference);

        var list = await admin.GetFromJsonAsync<PagedResult<LegalSourceSummaryResponse>>(
            $"{AdminPath}?status=draft&search={reference}",
            TestContext.Current.CancellationToken);

        Assert.Equal(1, list!.TotalCount);
        Assert.Equal(id, list.Items[0].Id);
    }

    private HttpClient CreateAdminClient(out Guid adminId)
    {
        adminId = Guid.NewGuid();
        return factory.CreateUserClient(adminId, "admin@example.com", "admin");
    }

    private static object MetadataBody(
        string? reference = null,
        string title = "Synthetic Proclamation",
        string jurisdiction = "federal",
        string sourceType = "proclamation") => new
    {
        title,
        jurisdiction,
        sourceType,
        referenceNumber = reference ?? "REF-" + Guid.NewGuid().ToString("N")[..8],
        issuingBody = "House of Peoples' Representatives",
        languageCode = "en",
        summary = "A synthetic source for tests.",
        publicationDate = "2026-01-01",
        effectiveDate = "2026-02-01",
    };

    private static object VersionBody(string marker) => new
    {
        changeNote = "First release",
        effectiveFrom = "2026-02-01",
        articles = new[]
        {
            new { articleNumber = "Article 1", heading = "Scope", content = $"This provision covers {marker} matters.", sequence = 1 },
            new { articleNumber = "Article 2", heading = "Application", content = $"It applies to {marker} disputes and related claims.", sequence = 2 },
        },
    };

    private static async Task<Guid> CreateDraftAsync(
        HttpClient admin,
        string reference,
        string jurisdiction = "federal",
        string sourceType = "proclamation")
    {
        var response = await admin.PostAsJsonAsync(
            AdminPath,
            MetadataBody(reference, jurisdiction: jurisdiction, sourceType: sourceType),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LegalSourceDetailResponse>(TestContext.Current.CancellationToken);
        return body!.Id;
    }

    private static async Task AddVersionAsync(HttpClient admin, Guid sourceId, string marker)
    {
        var response = await admin.PostAsJsonAsync(
            $"{AdminPath}/{sourceId}/versions",
            VersionBody(marker),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
