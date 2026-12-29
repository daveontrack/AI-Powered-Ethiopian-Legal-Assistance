namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Profile of the signed-in caller. The identity comes from the validated Supabase token;
/// the role and status come from the platform profile.
/// </summary>
/// <param name="Id">Supabase user id (token <c>sub</c>).</param>
/// <param name="Email">Email address.</param>
/// <param name="DisplayName">Display name.</param>
/// <param name="PhoneNumber">Optional phone number.</param>
/// <param name="Role">Platform role in snake_case, for example <c>public</c> or <c>lawyer_pending</c>.</param>
/// <param name="Status">Account status: <c>active</c>, <c>suspended</c> or <c>deactivated</c>.</param>
/// <param name="ExpiresAtUtc">Token expiry (UTC).</param>
public sealed record AuthUserResponse(
    Guid Id,
    string Email,
    string DisplayName,
    string? PhoneNumber,
    string Role,
    string Status,
    DateTimeOffset? ExpiresAtUtc);
