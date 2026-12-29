using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence;

/// <summary>
/// Foundation database context. Business modules add their own contexts and schemas
/// and are registered the same way as this one.
/// </summary>
public sealed class LegalAssistanceDbContext(DbContextOptions<LegalAssistanceDbContext> options)
    : DbContext(options)
{
    /// <summary>Default PostgreSQL schema for foundation tables.</summary>
    public const string Schema = "platform";

    /// <summary>Gets the audit trail.</summary>
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LegalAssistanceDbContext).Assembly);
    }
}
