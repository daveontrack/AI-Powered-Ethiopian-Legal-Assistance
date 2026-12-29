using Microsoft.Extensions.Options;

namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Fails startup when the frontend origins are missing or unsafe.
/// The API never uses a wildcard origin, in any environment.
/// </summary>
public sealed class FrontendOptionsValidator : IValidateOptions<FrontendOptions>
{
    public ValidateOptionsResult Validate(string? name, FrontendOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (options.AllowedOrigins.Length == 0)
        {
            failures.Add(
                $"{FrontendOptions.SectionName}:AllowedOrigins must contain at least one origin. " +
                "Set Frontend__AllowedOrigins__0 (or Frontend__AllowedOrigins with comma-separated values).");
        }

        foreach (var origin in options.AllowedOrigins)
        {
            if (origin == "*")
            {
                failures.Add($"{FrontendOptions.SectionName}:AllowedOrigins must not use the '*' wildcard.");
                continue;
            }

            if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                failures.Add($"{FrontendOptions.SectionName}:AllowedOrigins contains an invalid origin: {origin}.");
            }
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
