using EthiopianLegal.Infrastructure.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace EthiopianLegal.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> create the context without starting the API host.
/// Reads <c>ConnectionStrings:DefaultConnection</c> from appsettings, user secrets
/// or environment variables.
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LegalAssistanceDbContext>
{
    private const string FallbackConnectionString =
        "Host=localhost;Port=5432;Database=ethiopian_legal;Username=postgres;Password=postgres";

    public LegalAssistanceDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        string connectionString;
        try
        {
            connectionString = DatabaseConnection.Resolve(
                configuration.GetConnectionString(DatabaseConnection.DefaultConnectionName)
                ?? configuration["Database:ConnectionString"]);
        }
        catch (InvalidOperationException)
        {
            // Design-time only: building a migration does not open a connection.
            connectionString = FallbackConnectionString;
        }

        var options = new DbContextOptionsBuilder<LegalAssistanceDbContext>()
            .UseNpgsql(
                connectionString,
                npgsql => npgsql.MigrationsHistoryTable(
                    "__ef_migrations_history",
                    LegalAssistanceDbContext.Schema))
            .Options;

        return new LegalAssistanceDbContext(options);
    }
}
