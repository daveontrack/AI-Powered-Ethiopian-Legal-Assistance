using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.Infrastructure.Persistence.Repositories;

public sealed class ResearchRepository(LegalAssistanceDbContext context) : IResearchRepository
{
    public async Task<ResearchProject?> FindProjectAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.ResearchProjects.Include(x => x.Queries).Include(x => x.Sessions).ThenInclude(s => s.Results).Include(x => x.SavedReferences).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task AddProjectAsync(ResearchProject project, CancellationToken cancellationToken = default) => await context.ResearchProjects.AddAsync(project, cancellationToken);
    public async Task<IReadOnlyList<ResearchProject>> ListProjectsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) => await context.ResearchProjects.AsNoTracking().Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    public async Task AddSessionAsync(ResearchSession session, CancellationToken cancellationToken = default) => await context.ResearchSessions.AddAsync(session, cancellationToken);
    public async Task AddReferenceAsync(SavedReference reference, CancellationToken cancellationToken = default) => await context.SavedReferences.AddAsync(reference, cancellationToken);
    public async Task<IReadOnlyList<SavedReference>> ListReferencesByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) => await context.SavedReferences.AsNoTracking().Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class DraftingRepository(LegalAssistanceDbContext context) : IDraftingRepository
{
    public async Task<DraftDocument?> FindDocumentAsync(Guid id, CancellationToken cancellationToken = default) =>
        await context.DraftDocuments.Include(x => x.Versions).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task AddDocumentAsync(DraftDocument document, CancellationToken cancellationToken = default) => await context.DraftDocuments.AddAsync(document, cancellationToken);
    public async Task<IReadOnlyList<DraftDocument>> ListDocumentsByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) => await context.DraftDocuments.AsNoTracking().Include(x => x.Versions).Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.UpdatedAt).ToListAsync(cancellationToken);
    public async Task AddVersionAsync(DraftVersion version, CancellationToken cancellationToken = default) => await context.DraftVersions.AddAsync(version, cancellationToken);
    public async Task<IReadOnlyList<DraftTemplate>> ListTemplatesAsync(CancellationToken cancellationToken = default) => await context.DraftTemplates.AsNoTracking().OrderBy(x => x.Name).ToListAsync(cancellationToken);
    public async Task AddTemplateAsync(DraftTemplate template, CancellationToken cancellationToken = default) => await context.DraftTemplates.AddAsync(template, cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class AppointmentRepository(LegalAssistanceDbContext context) : IAppointmentRepository
{
    public async Task<Appointment?> FindAsync(Guid id, CancellationToken cancellationToken = default) => await context.Appointments.Include(x => x.Participants).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task AddAsync(Appointment appointment, CancellationToken cancellationToken = default) => await context.Appointments.AddAsync(appointment, cancellationToken);
    public async Task<IReadOnlyList<Appointment>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default) => await context.Appointments.AsNoTracking().Include(x => x.Participants).Where(x => x.LawyerId == userId || x.ClientId == userId).OrderByDescending(x => x.StartAt).ToListAsync(cancellationToken);
    public async Task<bool> HasConflictAsync(Guid lawyerId, DateTimeOffset startAt, DateTimeOffset endAt, Guid? excludeId, CancellationToken cancellationToken = default)
    {
        var query = context.Appointments.Where(x => x.LawyerId == lawyerId && x.Status != AppointmentStatus.Cancelled && x.Status != AppointmentStatus.Rejected && x.StartAt < endAt && x.EndAt > startAt);
        if (excludeId.HasValue) query = query.Where(x => x.Id != excludeId.Value);
        return await query.AnyAsync(cancellationToken);
    }
    public async Task AddSlotAsync(AvailabilitySlot slot, CancellationToken cancellationToken = default) => await context.AvailabilitySlots.AddAsync(slot, cancellationToken);
    public async Task<IReadOnlyList<AvailabilitySlot>> ListSlotsByLawyerAsync(Guid lawyerId, CancellationToken cancellationToken = default) => await context.AvailabilitySlots.AsNoTracking().Where(x => x.LawyerId == lawyerId).OrderBy(x => x.StartAt).ToListAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class TaskRepository(LegalAssistanceDbContext context) : ITaskRepository
{
    public async Task<TaskItem?> FindAsync(Guid id, CancellationToken cancellationToken = default) => await context.Tasks.Include(x => x.Assignments).Include(x => x.Activities).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task AddAsync(TaskItem task, CancellationToken cancellationToken = default) => await context.Tasks.AddAsync(task, cancellationToken);
    public async Task<IReadOnlyList<TaskItem>> ListByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) => await context.Tasks.AsNoTracking().Include(x => x.Assignments).Where(x => x.OwnerId == ownerId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class ContactRepository(LegalAssistanceDbContext context) : IContactRepository
{
    public async Task<Contact?> FindAsync(Guid id, CancellationToken cancellationToken = default) => await context.Contacts.Include(x => x.ContactNotes).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task AddAsync(Contact contact, CancellationToken cancellationToken = default) => await context.Contacts.AddAsync(contact, cancellationToken);
    public async Task<IReadOnlyList<Contact>> ListByOwnerAsync(Guid ownerId, CancellationToken cancellationToken = default) => await context.Contacts.AsNoTracking().Include(x => x.ContactNotes).Where(x => x.OwnerId == ownerId).OrderBy(x => x.Name).ToListAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class NotificationRepository(LegalAssistanceDbContext context) : INotificationRepository
{
    public async Task<Notification?> FindAsync(Guid id, CancellationToken cancellationToken = default) => await context.Notifications.FindAsync([id], cancellationToken);
    public async Task AddAsync(Notification notification, CancellationToken cancellationToken = default) => await context.Notifications.AddAsync(notification, cancellationToken);
    public async Task<IReadOnlyList<Notification>> ListByRecipientAsync(Guid recipientId, CancellationToken cancellationToken = default) => await context.Notifications.AsNoTracking().Where(x => x.RecipientId == recipientId).OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    public async Task<NotificationPreference?> FindPreferenceAsync(Guid userId, CancellationToken cancellationToken = default) => await context.NotificationPreferences.FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    public async Task AddPreferenceAsync(NotificationPreference preference, CancellationToken cancellationToken = default) => await context.NotificationPreferences.AddAsync(preference, cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}

public sealed class SystemConfigurationRepository(LegalAssistanceDbContext context) : ISystemConfigurationRepository
{
    public async Task<SystemConfiguration?> FindAsync(Guid id, CancellationToken cancellationToken = default) => await context.SystemConfigurations.Include(x => x.Changes).FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    public async Task<SystemConfiguration?> FindByKeyAsync(string key, CancellationToken cancellationToken = default) => await context.SystemConfigurations.Include(x => x.Changes).FirstOrDefaultAsync(x => x.Key == key, cancellationToken);
    public async Task AddAsync(SystemConfiguration config, CancellationToken cancellationToken = default) => await context.SystemConfigurations.AddAsync(config, cancellationToken);
    public async Task<IReadOnlyList<SystemConfiguration>> ListAsync(CancellationToken cancellationToken = default) => await context.SystemConfigurations.AsNoTracking().OrderBy(x => x.Key).ToListAsync(cancellationToken);
    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => context.SaveChangesAsync(cancellationToken);
}
