using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.Domain.Entities;

public sealed class Notification : Entity
{
    private Notification() { }
    private Notification(Guid recipientId, NotificationType type, string title, string body, NotificationChannel channel)
    {
        RecipientId = recipientId;
        Type = type;
        Title = title;
        Body = body;
        Channel = channel;
        DeliveryStatus = NotificationDeliveryStatus.Pending;
    }
    public Guid RecipientId { get; private set; }
    public NotificationType Type { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public NotificationChannel Channel { get; private set; }
    public NotificationDeliveryStatus DeliveryStatus { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }

    public static Notification Create(Guid recipientId, NotificationType type, string title, string body, NotificationChannel channel = NotificationChannel.InApp)
    {
        if (recipientId == Guid.Empty) throw new DomainException("A notification needs a recipient.");
        if (string.IsNullOrWhiteSpace(title)) throw new DomainException("A notification title is required.");
        return new Notification(recipientId, type, title.Trim(), body?.Trim() ?? string.Empty, channel);
    }
    public void MarkSent() => DeliveryStatus = NotificationDeliveryStatus.Sent;
    public void MarkFailed() => DeliveryStatus = NotificationDeliveryStatus.Failed;
    public void MarkRead(DateTimeOffset at) => ReadAt = at;
}
