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

    // Evidence
    public DbSet<EvidenceRecord> EvidenceRecords => Set<EvidenceRecord>();
    public DbSet<EvidenceFile> EvidenceFiles => Set<EvidenceFile>();
    public DbSet<EvidenceMetadata> EvidenceMetadataItems => Set<EvidenceMetadata>();
    public DbSet<EvidencePermission> EvidencePermissions => Set<EvidencePermission>();
    public DbSet<EvidenceChainOfCustody> EvidenceChainOfCustodyItems => Set<EvidenceChainOfCustody>();
    public DbSet<EvidenceActivity> EvidenceActivities => Set<EvidenceActivity>();

    // Research
    public DbSet<ResearchProject> ResearchProjects => Set<ResearchProject>();
    public DbSet<ResearchQuery> ResearchQueries => Set<ResearchQuery>();
    public DbSet<ResearchSession> ResearchSessions => Set<ResearchSession>();
    public DbSet<ResearchResult> ResearchResults => Set<ResearchResult>();
    public DbSet<SavedReference> SavedReferences => Set<SavedReference>();

    // Drafting
    public DbSet<DraftDocument> DraftDocuments => Set<DraftDocument>();
    public DbSet<DraftVersion> DraftVersions => Set<DraftVersion>();
    public DbSet<DraftTemplate> DraftTemplates => Set<DraftTemplate>();

    // Appointments
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentParticipant> AppointmentParticipants => Set<AppointmentParticipant>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();

    // Tasks
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskAssignment> TaskAssignments => Set<TaskAssignment>();
    public DbSet<TaskActivity> TaskActivities => Set<TaskActivity>();

    // Contacts
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<ContactNote> ContactNotes => Set<ContactNote>();

    // Notifications
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();

    // Admin
    public DbSet<SystemConfiguration> SystemConfigurations => Set<SystemConfiguration>();
    public DbSet<ConfigurationChange> ConfigurationChanges => Set<ConfigurationChange>();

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
