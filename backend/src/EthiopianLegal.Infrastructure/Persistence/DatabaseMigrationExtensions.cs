using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EthiopianLegal.Infrastructure.Persistence;

/// <summary>
/// Development helper to apply pending migrations on startup.
/// </summary>
public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies pending migrations for <see cref="LegalAssistanceDbContext"/>.
    /// Call only when <c>Database:ApplyMigrationsOnStartup</c> is <c>true</c>.
    /// </summary>
    public static async Task ApplyMigrationsAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(services);

        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<LegalAssistanceDbContext>();
        await context.Database.MigrateAsync(cancellationToken);
    }
}
