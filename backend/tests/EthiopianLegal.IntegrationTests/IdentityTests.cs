using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using EthiopianLegal.API.Authentication;
using EthiopianLegal.API.Controllers;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;
using EthiopianLegal.IntegrationTests.TestSupport;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.IntegrationTests;

public sealed class IdentityTests(IdentityApiFactory factory) : IClassFixture<IdentityApiFactory>
{
    private const string MePath = "/api/v1/auth/me";
    private const string ProtectedPath = "/api/v1/test/protected";

    [Fact]
    public async Task Me_FirstCall_CreatesProfileAndAuditEntry()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId, "New.User@Example.com", "lawyer_pending", "New User");

        var response = await client.GetAsync(MePath, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthUserResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(body);
        Assert.Equal(userId, body.Id);
        Assert.Equal("new.user@example.com", body.Email);
        Assert.Equal("New User", body.DisplayName);
        Assert.Equal("lawyer_pending", body.Role);
        Assert.Equal("active", body.Status);
        Assert.NotNull(body.ExpiresAtUtc);

        var counts = await factory.WithDbContextAsync(async context => (
            await context.UserProfiles.CountAsync(profile => profile.Id == userId, TestContext.Current.CancellationToken),
            await context.AuditEntries.CountAsync(
                entry => entry.Action == "identity.profile-created" && entry.ActorId == userId,
                TestContext.Current.CancellationToken)));

        Assert.Equal(1, counts.Item1);
        Assert.Equal(1, counts.Item2);
    }

    [Fact]
    public async Task Me_SecondCall_DoesNotCreateSecondProfile()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId);

        await client.GetAsync(MePath, TestContext.Current.CancellationToken);
        await client.GetAsync(MePath, TestContext.Current.CancellationToken);

        var count = await factory.WithDbContextAsync(context =>
            context.UserProfiles.CountAsync(profile => profile.Id == userId, TestContext.Current.CancellationToken));

        Assert.Equal(1, count);
    }

    [Fact]
    public async Task Me_UnknownRole_FallsBackToPublic()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId, role: "not-a-role");

        var response = await client.GetAsync(MePath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<AuthUserResponse>(TestContext.Current.CancellationToken);

        Assert.Equal("public", body?.Role);
    }

    [Fact]
    public async Task Me_TokenRoleChange_UpdatesStoredRole()
    {
        var userId = Guid.NewGuid();
        using var publicClient = factory.CreateUserClient(userId, role: "public");
        await publicClient.GetAsync(MePath, TestContext.Current.CancellationToken);

        using var lawyerClient = factory.CreateUserClient(userId, role: "lawyer");
        var response = await lawyerClient.GetAsync(MePath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<AuthUserResponse>(TestContext.Current.CancellationToken);

        Assert.Equal("lawyer", body?.Role);
        var storedRole = await factory.WithDbContextAsync(async context =>
            (await context.UserProfiles.SingleAsync(profile => profile.Id == userId, TestContext.Current.CancellationToken)).Role);
        Assert.Equal(UserRole.Lawyer, storedRole);
    }

    [Fact]
    public async Task UpdateMe_ChangesDisplayNameAndPhone()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId);
        await client.GetAsync(MePath, TestContext.Current.CancellationToken);

        var response = await client.PutAsJsonAsync(
            MePath,
            new UpdateOwnProfileRequest("  Updated Name ", " 0911000000 "),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<AuthUserResponse>(TestContext.Current.CancellationToken);
        Assert.Equal("Updated Name", body?.DisplayName);
        Assert.Equal("0911000000", body?.PhoneNumber);

        var auditExists = await factory.WithDbContextAsync(context =>
            context.AuditEntries.AnyAsync(
                entry => entry.Action == "identity.profile-updated" && entry.ActorId == userId,
                TestContext.Current.CancellationToken));
        Assert.True(auditExists);
    }

    [Fact]
    public async Task UpdateMe_EmptyDisplayName_Returns400ProblemDetails()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId);
        await client.GetAsync(MePath, TestContext.Current.CancellationToken);

        var response = await client.PutAsJsonAsync(
            MePath,
            new UpdateOwnProfileRequest("   ", null),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task SuspendedUser_CanReadOwnStatus()
    {
        var userId = Guid.NewGuid();
        await SeedSuspendedProfileAsync(userId);
        using var client = factory.CreateUserClient(userId, "blocked@example.com", "lawyer");

        var response = await client.GetAsync(MePath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadFromJsonAsync<AuthUserResponse>(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("suspended", body?.Status);
    }

    [Fact]
    public async Task SuspendedUser_IsBlockedFromOtherEndpoints()
    {
        var userId = Guid.NewGuid();
        await SeedSuspendedProfileAsync(userId);
        using var client = factory.CreateUserClient(userId, "blocked@example.com", "lawyer");

        var response = await client.GetAsync(ProtectedPath, TestContext.Current.CancellationToken);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Contains("account_suspended", body, StringComparison.Ordinal);
        Assert.Contains("\"code\"", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ActiveUser_CanUseProtectedEndpoint()
    {
        var userId = Guid.NewGuid();
        using var client = factory.CreateUserClient(userId);

        var response = await client.GetAsync(ProtectedPath, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutCredentials_Returns401()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync(ProtectedPath, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Policies_EnforceRoleHierarchy()
    {
        using var scope = factory.Services.CreateScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

        var publicUser = CreatePrincipal("public");
        var lawyer = CreatePrincipal("lawyer");
        var admin = CreatePrincipal("admin");
        var superAdmin = CreatePrincipal("super_admin");

        Assert.True((await authorization.AuthorizeAsync(publicUser, null, AuthorizationPolicies.Authenticated)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(publicUser, null, AuthorizationPolicies.Lawyer)).Succeeded);

        Assert.True((await authorization.AuthorizeAsync(lawyer, null, AuthorizationPolicies.Lawyer)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(lawyer, null, AuthorizationPolicies.Admin)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(lawyer, null, AuthorizationPolicies.SuperAdmin)).Succeeded);

        Assert.True((await authorization.AuthorizeAsync(admin, null, AuthorizationPolicies.Lawyer)).Succeeded);
        Assert.True((await authorization.AuthorizeAsync(admin, null, AuthorizationPolicies.Admin)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(admin, null, AuthorizationPolicies.SuperAdmin)).Succeeded);

        Assert.True((await authorization.AuthorizeAsync(superAdmin, null, AuthorizationPolicies.Lawyer)).Succeeded);
        Assert.True((await authorization.AuthorizeAsync(superAdmin, null, AuthorizationPolicies.Admin)).Succeeded);
        Assert.True((await authorization.AuthorizeAsync(superAdmin, null, AuthorizationPolicies.SuperAdmin)).Succeeded);
    }

    private Task SeedSuspendedProfileAsync(Guid userId) =>
        factory.WithDbContextAsync(async context =>
        {
            var profile = UserProfile.Register(
                userId,
                PersonName.Create("Blocked User"),
                EmailAddress.Create("blocked@example.com"),
                UserRole.Public);
            profile.Suspend(DateTimeOffset.UtcNow, "Abuse report");
            context.UserProfiles.Add(profile);
            return await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        });

    private static ClaimsPrincipal CreatePrincipal(string role)
    {
        var identity = new ClaimsIdentity(
            [
                new Claim("sub", Guid.NewGuid().ToString()),
                new Claim(SupabaseClaimsTransformation.RoleClaimType, role),
            ],
            authenticationType: "Bearer",
            nameType: "sub",
            roleType: "user_role");

        return new ClaimsPrincipal(identity);
    }
}
