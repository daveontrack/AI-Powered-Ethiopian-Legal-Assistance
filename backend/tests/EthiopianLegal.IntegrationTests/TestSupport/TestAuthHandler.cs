using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EthiopianLegal.IntegrationTests.TestSupport;

/// <summary>
/// Test-only authentication scheme. It builds a principal with the same claim shape as
/// a Supabase access token, so the claims transformation and policies run for real.
/// </summary>
public sealed class TestAuthHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "Test";

    public const string SubjectHeader = "X-Test-Sub";
    public const string EmailHeader = "X-Test-Email";
    public const string RoleHeader = "X-Test-Role";
    public const string NameHeader = "X-Test-Name";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var subject = Request.Headers[SubjectHeader].ToString();
        if (string.IsNullOrWhiteSpace(subject))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var role = Request.Headers[RoleHeader].ToString();
        var claims = new List<Claim>
        {
            new("sub", subject),
            new("role", "authenticated"),
            new("exp", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture)),
            new("app_metadata", JsonSerializer.Serialize(new { role = string.IsNullOrWhiteSpace(role) ? "public" : role })),
        };

        var email = Request.Headers[EmailHeader].ToString();
        if (!string.IsNullOrWhiteSpace(email))
        {
            claims.Add(new Claim("email", email));
        }

        var name = Request.Headers[NameHeader].ToString();
        if (!string.IsNullOrWhiteSpace(name))
        {
            claims.Add(new Claim("user_metadata", JsonSerializer.Serialize(new { full_name = name })));
        }

        var identity = new ClaimsIdentity(claims, SchemeName);
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
