using EthiopianLegal.Infrastructure.Persistence;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace EthiopianLegal.UnitTests.Persistence;

public sealed class DatabaseHealthCheckTests
{
    [Fact]
    public async Task UnreachableDatabase_ReportsUnhealthy()
    {
        var connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = "127.0.0.1",
            Port = 1,
            Database = "missing",
            Username = "missing",
            Timeout = 1,
            Pooling = false,
        }.ConnectionString;

        await using var dataSource = NpgsqlDataSource.Create(connectionString);
        var check = new DatabaseHealthCheck(dataSource);
        var context = new HealthCheckContext
        {
            Registration = new HealthCheckRegistration("database", check, HealthStatus.Unhealthy, tags: ["ready"]),
        };

        var result = await check.CheckHealthAsync(context, TestContext.Current.CancellationToken);

        Assert.Equal(HealthStatus.Unhealthy, result.Status);
    }
}
