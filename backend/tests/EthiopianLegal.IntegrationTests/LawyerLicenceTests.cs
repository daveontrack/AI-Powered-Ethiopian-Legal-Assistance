using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using EthiopianLegal.API.Controllers;
using EthiopianLegal.IntegrationTests.TestSupport;

namespace EthiopianLegal.IntegrationTests;

public sealed class LawyerLicenceTests(IdentityApiFactory factory) : IClassFixture<IdentityApiFactory>
{
    private const string ApplicationsPath = "/api/v1/lawyers/licence-application";
    private const string StatusPath = "/api/v1/lawyers/licence-status";
    private const string AdminPath = "/api/v1/admin/licence-applications";

    [Fact]
    public async Task Submit_ThenStatusAndProfileRole()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId, "abebe@example.com");

        var submitResponse = await client.PostAsJsonAsync(
            ApplicationsPath,
            CreateBody(),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, submitResponse.StatusCode);
        var created = await submitResponse.Content.ReadFromJsonAsync<LawyerLicenceApplicationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal("submitted", created.Status);
        Assert.StartsWith("LIC-", created.LicenceNumber, StringComparison.Ordinal);

        var statusResponse = await client.GetAsync(StatusPath, TestContext.Current.CancellationToken);
        var status = await statusResponse.Content.ReadFromJsonAsync<LicenceStatusResponse>(TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, statusResponse.StatusCode);
        Assert.Equal("submitted", status?.Status);
        Assert.Equal(created.Id, status?.Application?.Id);

        var me = await client.GetFromJsonAsync<AuthUserResponse>("/api/v1/auth/me", TestContext.Current.CancellationToken);
        Assert.Equal("lawyer_pending", me?.Role);
    }

    [Fact]
    public async Task Submit_Duplicate_Returns409()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId, "duplicate@example.com");
        await client.PostAsJsonAsync(ApplicationsPath, CreateBody(), TestContext.Current.CancellationToken);

        var response = await client.PostAsJsonAsync(
            ApplicationsPath,
            CreateBody(),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Submit_MissingLicenceNumber_Returns422()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId, "invalid@example.com");

        var response = await client.PostAsJsonAsync(
            ApplicationsPath,
            new { fullName = "Abebe", licenceType = "Federal advocate", expiryDate = "2028-12-31" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Submit_WithoutToken_Returns401()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            ApplicationsPath,
            CreateBody(),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Admin_Approve_PromotesApplicantToLawyer()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "approved@example.com");
        var applicationId = await SubmitAsync(applicant);
        var adminId = Guid.NewGuid();
        using var admin = factory.CreateUserClient(adminId, "admin@example.com", "admin");

        var response = await admin.PostAsync(
            $"{AdminPath}/{applicationId}/approve",
            content: null,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LawyerLicenceApplicationResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("approved", body?.Status);
        Assert.Equal(adminId, body?.ReviewerProfileId);

        // The token still says public. The approved lawyer role is kept.
        var me = await applicant.GetFromJsonAsync<AuthUserResponse>("/api/v1/auth/me", TestContext.Current.CancellationToken);
        Assert.Equal("lawyer", me?.Role);
    }

    [Fact]
    public async Task NonAdmin_CannotApprove()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "not-admin@example.com");
        var applicationId = await SubmitAsync(applicant);

        var response = await applicant.PostAsync(
            $"{AdminPath}/{applicationId}/approve",
            content: null,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Admin_Reject_WithReason_SetsStatusAndPublicRole()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "rejected@example.com");
        var applicationId = await SubmitAsync(applicant);
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");

        var response = await admin.PostAsJsonAsync(
            $"{AdminPath}/{applicationId}/reject",
            new { reason = "Licence could not be verified." },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LawyerLicenceApplicationResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("rejected", body?.Status);
        Assert.Equal("Licence could not be verified.", body?.ReviewNotes);

        var me = await applicant.GetFromJsonAsync<AuthUserResponse>("/api/v1/auth/me", TestContext.Current.CancellationToken);
        Assert.Equal("public", me?.Role);
    }

    [Fact]
    public async Task Admin_Reject_WithoutReason_Returns422()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "no-reason@example.com");
        var applicationId = await SubmitAsync(applicant);
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");

        var response = await admin.PostAsJsonAsync(
            $"{AdminPath}/{applicationId}/reject",
            new { },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Admin_RequestInfo_ThenApplicantResubmits()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "resubmit@example.com");
        var applicationId = await SubmitAsync(applicant);
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");

        var infoResponse = await admin.PostAsJsonAsync(
            $"{AdminPath}/{applicationId}/request-info",
            new { note = "Send a clearer copy." },
            TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, infoResponse.StatusCode);

        var statusAfterInfo = await applicant.GetFromJsonAsync<LicenceStatusResponse>(StatusPath, TestContext.Current.CancellationToken);
        Assert.Equal("additional_info_requested", statusAfterInfo?.Status);

        var resubmitBody = CreateBody(licenceNumber: "LIC-" + Guid.NewGuid().ToString("N")[..8]);
        var resubmitResponse = await applicant.PostAsJsonAsync(
            ApplicationsPath,
            resubmitBody,
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, resubmitResponse.StatusCode);
        var body = await resubmitResponse.Content.ReadFromJsonAsync<LawyerLicenceApplicationResponse>(TestContext.Current.CancellationToken);
        Assert.Equal(applicationId, body?.Id);
        Assert.Equal("submitted", body?.Status);
        Assert.Null(body?.ReviewNotes);
    }

    [Fact]
    public async Task Admin_List_FiltersByStatusAndValidatesStatus()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "listed@example.com");
        var applicationId = await SubmitAsync(applicant);
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");

        var response = await admin.GetAsync(
            $"{AdminPath}?status=submitted&page=1&pageSize=10",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var root = document.RootElement;
        Assert.True(root.GetProperty("totalCount").GetInt32() >= 1);
        Assert.Equal(1, root.GetProperty("page").GetInt32());
        Assert.Contains(
            root.GetProperty("items").EnumerateArray(),
            item => item.GetProperty("id").GetGuid() == applicationId && item.GetProperty("status").GetString() == "submitted");

        var badStatus = await admin.GetAsync($"{AdminPath}?status=weird", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
    }

    [Fact]
    public async Task Admin_Get_MissingApplication_Returns404()
    {
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");

        var response = await admin.GetAsync($"{AdminPath}/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Admin_ApproveTwice_Returns400()
    {
        var applicantId = Guid.NewGuid();
        using var applicant = factory.CreateUserClient(applicantId, "twice@example.com");
        var applicationId = await SubmitAsync(applicant);
        using var admin = factory.CreateUserClient(Guid.NewGuid(), "admin@example.com", "admin");
        await admin.PostAsync($"{AdminPath}/{applicationId}/approve", null, TestContext.Current.CancellationToken);

        var second = await admin.PostAsync($"{AdminPath}/{applicationId}/approve", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, second.StatusCode);
    }

    private static object CreateBody(string? licenceNumber = null) => new
    {
        fullName = "Abebe Bikila",
        email = "abebe@example.com",
        phoneNumber = "0911000000",
        licenceNumber = licenceNumber ?? "LIC-" + Guid.NewGuid().ToString("N")[..8],
        licenceType = "Federal advocate",
        expiryDate = "2028-12-31",
    };

    private static async Task<Guid> SubmitAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync(
            ApplicationsPath,
            CreateBody(),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<LawyerLicenceApplicationResponse>(TestContext.Current.CancellationToken);
        return body!.Id;
    }
}
