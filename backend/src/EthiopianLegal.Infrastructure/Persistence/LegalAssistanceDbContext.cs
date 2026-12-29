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

    /// <summary>PostgreSQL schema for business tables.</summary>
    public const string BusinessSchema = "legal";

    /// <summary>Gets the audit trail.</summary>
    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    /// <summary>Gets the user profiles.</summary>
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

    /// <summary>Gets the lawyer licence applications.</summary>
    public DbSet<LawyerLicenceApplication> LawyerLicenceApplications => Set<LawyerLicenceApplication>();

    /// <summary>Gets the legal cases.</summary>
    public DbSet<LegalCase> LegalCases => Set<LegalCase>();

    /// <summary>Gets the case documents.</summary>
    public DbSet<CaseDocument> CaseDocuments => Set<CaseDocument>();

    /// <summary>Gets the validated legal library sources.</summary>
    public DbSet<LegalSource> LegalSources => Set<LegalSource>();

    /// <summary>Gets the versions of legal sources.</summary>
    public DbSet<LegalSourceVersion> LegalSourceVersions => Set<LegalSourceVersion>();

    /// <summary>Gets the articles of legal source versions.</summary>
    public DbSet<LegalArticle> LegalArticles => Set<LegalArticle>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LegalAssistanceDbContext).Assembly);
    }
}
