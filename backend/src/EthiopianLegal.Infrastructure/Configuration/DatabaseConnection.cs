namespace EthiopianLegal.Infrastructure.Configuration;

/// <summary>
/// Turns a connection string or a PostgreSQL URL into an Npgsql connection string.
/// </summary>
public static class DatabaseConnection
{
    /// <summary>Configuration key of the main connection string.</summary>
    public const string DefaultConnectionName = "DefaultConnection";

    private const string PostgresScheme = "postgres";
    private const string PostgresqlScheme = "postgresql";

    /// <summary>
    /// Returns a usable Npgsql connection string from configuration.
    /// </summary>
    /// <exception cref="InvalidOperationException">No connection string is configured.</exception>
    public static string Resolve(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "No database is configured. Set the ConnectionStrings__DefaultConnection environment " +
                "variable, or ConnectionStrings:DefaultConnection in appsettings.");
        }

        return Normalize(connectionString.Trim());
    }

    /// <summary>
    /// Converts a <c>postgres://</c> or <c>postgresql://</c> URL into an Npgsql connection
    /// string. Other values are returned unchanged.
    /// </summary>
    public static string Normalize(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            (uri.Scheme != PostgresScheme && uri.Scheme != PostgresqlScheme))
        {
            return value;
        }

        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new Npgsql.NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : null,
        };

        if (builder.Database.Length == 0)
        {
            throw new InvalidOperationException("The database URL does not contain a database name.");
        }

        foreach (var pair in ParseQuery(uri.Query))
        {
            switch (pair.Key.ToLowerInvariant())
            {
                case "sslmode":
                    builder.SslMode = Enum.Parse<Npgsql.SslMode>(pair.Value, ignoreCase: true);
                    break;
                case "timeout":
                    builder.Timeout = int.Parse(pair.Value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
                case "command_timeout":
                    builder.CommandTimeout = int.Parse(pair.Value, System.Globalization.CultureInfo.InvariantCulture);
                    break;
            }
        }

        return builder.ConnectionString;
    }

    private static IEnumerable<KeyValuePair<string, string>> ParseQuery(string query)
    {
        foreach (var part in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var pair = part.Split('=', 2);
            if (pair.Length == 2)
            {
                yield return new KeyValuePair<string, string>(
                    Uri.UnescapeDataString(pair[0]),
                    Uri.UnescapeDataString(pair[1]));
            }
        }
    }
}
