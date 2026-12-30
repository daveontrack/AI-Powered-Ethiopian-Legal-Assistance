using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Admin;

public sealed class AdminService(
    ICurrentUser currentUser,
    ISystemConfigurationRepository configs,
    IEvidenceRepository evidence,
    ITaskRepository tasks,
    IContactRepository contacts,
    INotificationRepository notifications,
    IAppointmentRepository appointments)
{
    private Guid RequireAdmin() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<SystemConfiguration> CreateConfigAsync(string key, ConfigCategory category, string value, CancellationToken ct = default)
    {
        if (await configs.FindByKeyAsync(key, ct) is not null) throw new ConflictException("Configuration key already exists.");
        var config = SystemConfiguration.Create(key, category, value);
        await configs.AddAsync(config, ct);
        await configs.SaveChangesAsync(ct);
        await AddChangeAsync(config, null, value, ct);
        return config;
    }
    public async Task<IReadOnlyList<SystemConfiguration>> ListConfigsAsync(CancellationToken ct = default) => await configs.ListAsync(ct);
    public async Task<SystemConfiguration> GetConfigAsync(Guid id, CancellationToken ct = default) => await configs.FindAsync(id, ct) ?? throw new NotFoundException("Configuration", id);
    public async Task<SystemConfiguration> UpdateConfigAsync(Guid id, string value, CancellationToken ct = default)
    {
        var config = await GetConfigAsync(id, ct);
        var previous = config.Value;
        config.Update(value, RequireAdmin());
        await configs.SaveChangesAsync(ct);
        await AddChangeAsync(config, previous, value, ct);
        return config;
    }
    public async Task SetActiveAsync(Guid id, bool active, CancellationToken ct = default)
    {
        var config = await GetConfigAsync(id, ct);
        config.SetActive(active);
        await configs.SaveChangesAsync(ct);
    }
    private async Task AddChangeAsync(SystemConfiguration config, string? previous, string newValue, CancellationToken ct)
    {
        var change = new ConfigurationChange { SystemConfigurationId = config.Id, ChangedBy = currentUser.UserId, PreviousValue = previous, NewValue = newValue, ChangedAt = DateTimeOffset.UtcNow };
        config.Changes.Add(change);
        await configs.SaveChangesAsync(ct);
    }
    public async Task<object> GetReportSummaryAsync(CancellationToken ct = default)
    {
        var evidenceList = await evidence.ListByOwnerAsync(RequireAdmin(), ct);
        var taskList = await tasks.ListByOwnerAsync(RequireAdmin(), ct);
        var contactList = await contacts.ListByOwnerAsync(RequireAdmin(), ct);
        var notificationList = await notifications.ListByRecipientAsync(RequireAdmin(), ct);
        var appointmentList = await appointments.ListByUserAsync(RequireAdmin(), ct);
        return new
        {
            evidenceCount = evidenceList.Count,
            taskCount = taskList.Count,
            contactCount = contactList.Count,
            notificationCount = notificationList.Count,
            appointmentCount = appointmentList.Count,
        };
    }
}
