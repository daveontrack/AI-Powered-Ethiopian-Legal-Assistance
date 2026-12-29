namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Body of <c>PUT /api/v1/auth/me</c>. A <c>null</c> field keeps the current value.
/// </summary>
/// <param name="DisplayName">New display name. Trimmed, 1 to 200 characters.</param>
/// <param name="PhoneNumber">New phone number, at most 32 characters.</param>
public sealed record UpdateOwnProfileRequest(string? DisplayName, string? PhoneNumber);
