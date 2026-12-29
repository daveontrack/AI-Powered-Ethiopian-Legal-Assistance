using Microsoft.Extensions.Options;

namespace EthiopianLegal.API.Configuration;

/// <summary>
/// Fails startup when Supabase authentication cannot work.
/// </summary>
public sealed class SupabaseOptionsValidator : IValidateOptions<SupabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, SupabaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(options.Url))
        {
            failures.Add(
                $"{SupabaseOptions.SectionName}:Url is required. Set Supabase__Url to the project URL.");
        }
        else if (!Uri.TryCreate(options.Url, UriKind.Absolute, out var uri) ||
                 (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            failures.Add($"{SupabaseOptions.SectionName}:Url must be an absolute http(s) URL.");
        }
        else if (options.RequireHttpsMetadata && uri.Scheme != Uri.UriSchemeHttps)
        {
            failures.Add($"{SupabaseOptions.SectionName}:Url must use HTTPS unless RequireHttpsMetadata is false.");
        }

        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            failures.Add($"{SupabaseOptions.SectionName}:Audience is required.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
