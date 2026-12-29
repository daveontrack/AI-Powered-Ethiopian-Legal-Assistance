using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;

namespace EthiopianLegal.API.Authentication;

/// <summary>
/// Adds the platform role to the principal. The role comes from the Supabase
/// <c>app_metadata.role</c> claim, which only server-side administration can change.
/// <c>user_metadata</c> is intentionally ignored because users can edit it themselves.
/// </summary>
public sealed class SupabaseClaimsTransformation : IClaimsTransformation
{
    /// <summary>Claim type that holds the platform role.</summary>
    public const string RoleClaimType = "user_role";

    /// <summary>Role used when the token carries no platform role.</summary>
    public const string DefaultRole = "public";

    private const string AppMetadataClaimType = "app_metadata";

    public Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        if (principal.Identity?.IsAuthenticated != true || principal.Identity is not ClaimsIdentity identity)
        {
            return Task.FromResult(principal);
        }

        var role = ResolveRole(identity);

        if (!identity.HasClaim(RoleClaimType, role))
        {
            identity.AddClaim(new Claim(RoleClaimType, role));
        }

        return Task.FromResult(principal);
    }

    private static string ResolveRole(ClaimsIdentity identity)
    {
        var appMetadata = identity.FindFirst(AppMetadataClaimType)?.Value;

        if (string.IsNullOrWhiteSpace(appMetadata))
        {
            return DefaultRole;
        }

        try
        {
            using var document = JsonDocument.Parse(appMetadata);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return DefaultRole;
            }

            foreach (var propertyName in new[] { "role", "user_role" })
            {
                if (root.TryGetProperty(propertyName, out var value) &&
                    value.ValueKind == JsonValueKind.String)
                {
                    var role = value.GetString()?.Trim();
                    if (!string.IsNullOrEmpty(role))
                    {
                        return role;
                    }
                }
            }
        }
        catch (JsonException)
        {
            // A malformed app_metadata claim must not grant a role.
        }

        return DefaultRole;
    }
}
