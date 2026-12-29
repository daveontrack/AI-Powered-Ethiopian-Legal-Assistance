namespace EthiopianLegal.Infrastructure.Configuration;

/// <summary>
/// Database settings bound from the <c>Database</c> configuration section.
/// </summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    /// <summary>Gets or sets an explicit Npgsql connection string. Used when <c>DATABASE_URL</c> is not set.</summary>
    public string? ConnectionString { get; set; }

    /// <summary>Gets or sets a value that indicates whether pending migrations run at startup.</summary>
    public bool ApplyMigrationsOnStartup { get; set; }

    /// <summary>Gets or sets the command timeout in seconds.</summary>
    public int CommandTimeoutSeconds { get; set; } = 30;

    /// <summary>Gets or sets the number of transient failure retries for database commands.</summary>
    public int MaxRetryCount { get; set; } = 5;
}
