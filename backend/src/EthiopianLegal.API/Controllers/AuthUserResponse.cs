namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Identity of the signed-in caller, taken from the validated Supabase token.
/// </summary>
/// <param name="Id">Supabase user id (token <c>sub</c>).</param>
/// <param name="Email">Email address.</param>
/// <param name="Role">Platform role from <c>app_metadata.role</c>.</param>
/// <param name="ExpiresAtUtc">Token expiry (UTC).</param>
public sealed record AuthUserResponse(
    Guid? Id,
    string? Email,
    string Role,
    DateTimeOffset? ExpiresAtUtc);
