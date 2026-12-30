using EthiopianLegal.Domain.Entities;

namespace EthiopianLegal.Application.Interfaces;

public interface INotificationRepository
{
    Task<Notification?> FindAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Notification notification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Notification>> ListByRecipientAsync(Guid recipientId, CancellationToken cancellationToken = default);
    Task<NotificationPreference?> FindPreferenceAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddPreferenceAsync(NotificationPreference preference, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
