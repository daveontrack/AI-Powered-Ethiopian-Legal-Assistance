using Microsoft.Extensions.Options;

namespace EthiopianLegal.Infrastructure.Configuration;

/// <summary>
/// Fails startup when the database settings are unusable.
/// </summary>
public sealed class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        if (options.CommandTimeoutSeconds <= 0)
        {
            failures.Add($"{DatabaseOptions.SectionName}:CommandTimeoutSeconds must be greater than zero.");
        }

        if (options.MaxRetryCount < 0)
        {
            failures.Add($"{DatabaseOptions.SectionName}:MaxRetryCount cannot be negative.");
        }

        return failures.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(failures);
    }
}
