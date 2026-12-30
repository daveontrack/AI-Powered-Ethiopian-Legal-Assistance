using EthiopianLegal.Application.Common.Exceptions;
using EthiopianLegal.Application.Interfaces;
using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Application.Notifications;

public sealed class NotificationService(ICurrentUser currentUser, INotificationRepository repo)
{
    private Guid RequireUser() => currentUser.UserId ?? throw new DomainException("No user id.");
    public async Task<Notification> CreateAsync(Guid recipientId, NotificationType type, string title, string body, NotificationChannel channel, CancellationToken ct = default)
    {
        var notification = Notification.Create(recipientId, type, title, body, channel);
        await repo.AddAsync(notification, ct);
        await repo.SaveChangesAsync(ct);
        return notification;
    }
    public async Task<IReadOnlyList<Notification>> ListAsync(CancellationToken ct = default) => await repo.ListByRecipientAsync(RequireUser(), ct);
    public async Task MarkReadAsync(Guid id, CancellationToken ct = default)
    {
        var notification = await repo.FindAsync(id, ct) ?? throw new NotFoundException("Notification", id);
        if (notification.RecipientId != RequireUser()) throw new NotFoundException("Notification", id);
        notification.MarkRead(DateTimeOffset.UtcNow);
        await repo.SaveChangesAsync(ct);
    }
    public async Task<NotificationPreference> GetPreferenceAsync(CancellationToken ct = default)
    {
        var pref = await repo.FindPreferenceAsync(RequireUser(), ct);
        if (pref is null)
        {
            pref = new NotificationPreference { UserId = RequireUser(), Channel = NotificationChannel.InApp, IsEnabled = true };
            await repo.AddPreferenceAsync(pref, ct);
            await repo.SaveChangesAsync(ct);
        }
        return pref;
    }
    public async Task UpdatePreferenceAsync(NotificationChannel channel, bool isEnabled, CancellationToken ct = default)
    {
        var pref = await GetPreferenceAsync(ct);
        pref.Channel = channel;
        pref.IsEnabled = isEnabled;
        pref.UpdatedAt = DateTimeOffset.UtcNow;
        await repo.SaveChangesAsync(ct);
    }
}
