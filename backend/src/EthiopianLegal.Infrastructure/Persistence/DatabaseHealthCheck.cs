using Microsoft.Extensions.Diagnostics.HealthChecks;
using Npgsql;

namespace EthiopianLegal.Infrastructure.Persistence;

/// <summary>
/// Readiness check: can the API open a PostgreSQL connection?
/// The check timeout is set on the registration, so a dead database cannot stall readiness.
/// </summary>
public sealed class DatabaseHealthCheck(NpgsqlDataSource dataSource) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        try
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            return HealthCheckResult.Healthy("Database connection succeeded.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return new HealthCheckResult(
                context.Registration.FailureStatus,
                "Database check timed out.");
        }
        catch (Exception exception) when (exception is not OutOfMemoryException)
        {
            return new HealthCheckResult(
                context.Registration.FailureStatus,
                "Database connection failed.",
                exception);
        }
    }
}
