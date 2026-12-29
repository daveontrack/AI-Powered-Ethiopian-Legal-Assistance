using System.Net;
using System.Security.Claims;
using EthiopianLegal.API.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.IntegrationTests;

public sealed class AuthenticationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ProtectedPath = "/api/v1/auth/me";

    [Fact]
    public async Task Me_WithoutToken_Returns401ProblemDetails()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync(ProtectedPath, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.True(response.Headers.Contains("WWW-Authenticate"));
    }

    [Fact]
    public async Task Me_WithInvalidToken_Returns401()
    {
        using var client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, ProtectedPath);
        request.Headers.Add("Authorization", "Bearer not-a-real-token");

        var response = await client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ClaimsTransformation_AddsRoleFromAppMetadata()
    {
        var identity = CreateIdentity(new Claim(
            "app_metadata",
            """{"provider":"email","role":"lawyer"}"""));
        var principal = new ClaimsPrincipal(identity);

        var transformed = await new SupabaseClaimsTransformation().TransformAsync(principal);

        Assert.Equal("lawyer", transformed.FindFirst(SupabaseClaimsTransformation.RoleClaimType)?.Value);
    }

    [Fact]
    public async Task ClaimsTransformation_IgnoresUserMetadata()
    {
        var identity = CreateIdentity(new Claim(
            "user_metadata",
            """{"role":"super_admin"}"""));
        var principal = new ClaimsPrincipal(identity);

        var transformed = await new SupabaseClaimsTransformation().TransformAsync(principal);

        Assert.Equal(
            SupabaseClaimsTransformation.DefaultRole,
            transformed.FindFirst(SupabaseClaimsTransformation.RoleClaimType)?.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{\"role\":42}")]
    public async Task ClaimsTransformation_FallsBackToPublicRole(string appMetadata)
    {
        var identity = CreateIdentity(new Claim("app_metadata", appMetadata));
        var principal = new ClaimsPrincipal(identity);

        var transformed = await new SupabaseClaimsTransformation().TransformAsync(principal);

        Assert.Contains(
            transformed.Claims,
            claim => claim.Type == SupabaseClaimsTransformation.RoleClaimType &&
                     claim.Value == SupabaseClaimsTransformation.DefaultRole);
    }

    [Fact]
    public async Task Policies_CheckThePlatformRole()
    {
        using var scope = factory.Services.CreateScope();
        var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();

        var publicUser = CreatePrincipal("public");
        var lawyer = CreatePrincipal("lawyer");
        var admin = CreatePrincipal("super_admin");

        Assert.True((await authorization.AuthorizeAsync(publicUser, null, AuthorizationPolicies.Authenticated)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(publicUser, null, AuthorizationPolicies.Lawyer)).Succeeded);
        Assert.True((await authorization.AuthorizeAsync(lawyer, null, AuthorizationPolicies.Lawyer)).Succeeded);
        Assert.False((await authorization.AuthorizeAsync(lawyer, null, AuthorizationPolicies.Admin)).Succeeded);
        Assert.True((await authorization.AuthorizeAsync(admin, null, AuthorizationPolicies.Admin)).Succeeded);
    }

    private static ClaimsIdentity CreateIdentity(params Claim[] claims)
    {
        var identity = new ClaimsIdentity(claims, authenticationType: "Bearer", nameType: "sub", roleType: "user_role");
        identity.AddClaim(new Claim("sub", Guid.NewGuid().ToString()));
        return identity;
    }

    private static ClaimsPrincipal CreatePrincipal(string role)
    {
        var identity = CreateIdentity();
        identity.AddClaim(new Claim(SupabaseClaimsTransformation.RoleClaimType, role));
        return new ClaimsPrincipal(identity);
    }
}
