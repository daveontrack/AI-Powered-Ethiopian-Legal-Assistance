namespace EthiopianLegal.API.Controllers;

/// <summary>
/// Build and environment information of the running API.
/// </summary>
/// <param name="Name">API name.</param>
/// <param name="Version">Assembly version.</param>
/// <param name="Environment">Hosting environment name.</param>
/// <param name="ServerTimeUtc">Current UTC time of the server.</param>
public sealed record SystemInfoResponse(
    string Name,
    string? Version,
    string Environment,
    DateTimeOffset ServerTimeUtc);
