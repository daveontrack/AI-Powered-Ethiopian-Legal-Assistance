using System.Security.Claims;
using System.Text.Json;
using EthiopianLegal.Application.Interfaces;

namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Reads the caller identity from the validated Supabase token.
/// The API never reads a user id from a request body or query string.
/// </summary>
public sealed class HttpContextCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid? UserId
    {
        get
        {
            var subject = User?.FindFirstValue("sub") ?? User?.FindFirstValue(ClaimTypes.NameIdentifier);

            return Guid.TryParse(subject, out var userId) ? userId : null;
        }
    }

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

    public string? Email => User?.FindFirstValue("email");

    public string? DisplayName => ResolveDisplayName();

    public string Role =>
        User?.FindFirstValue(SupabaseClaimsTransformation.RoleClaimType)
        ?? SupabaseClaimsTransformation.DefaultRole;

    private ClaimsPrincipal? User => accessor.HttpContext?.User;

    private string? ResolveDisplayName()
    {
        var name = User?.FindFirstValue("name");
        if (!string.IsNullOrWhiteSpace(name))
        {
            return name;
        }

        var userMetadata = User?.FindFirstValue("user_metadata");
        if (string.IsNullOrWhiteSpace(userMetadata))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(userMetadata);
            if (document.RootElement.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            foreach (var propertyName in new[] { "full_name", "name" })
            {
                if (document.RootElement.TryGetProperty(propertyName, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    var candidate = value.GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(candidate))
                    {
                        return candidate;
                    }
                }
            }
        }
        catch (JsonException)
        {
            // A malformed metadata claim is ignored. The email local part is used instead.
        }

        return null;
    }
}
