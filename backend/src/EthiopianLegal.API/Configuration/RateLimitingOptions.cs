namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Rate limit settings bound from the <c>RateLimiting</c> configuration section.
/// </summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>Gets or sets the number of requests allowed per window and client.</summary>
    public int PermitLimit { get; set; } = 120;

    /// <summary>Gets or sets the window length in seconds.</summary>
    public int WindowSeconds { get; set; } = 60;
}
