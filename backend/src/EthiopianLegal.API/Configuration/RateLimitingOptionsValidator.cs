using Microsoft.Extensions.Options;

namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Fails startup when the rate limit settings are unusable.
/// </summary>
public sealed class RateLimitingOptionsValidator : IValidateOptions<RateLimitingOptions>
{
    public ValidateOptionsResult Validate(string? name, RateLimitingOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        return options.PermitLimit <= 0 || options.WindowSeconds <= 0
            ? ValidateOptionsResult.Fail(
                $"{RateLimitingOptions.SectionName}:PermitLimit and WindowSeconds must be greater than zero.")
            : ValidateOptionsResult.Success;
    }
}
