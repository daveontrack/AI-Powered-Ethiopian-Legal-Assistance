using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Body).HasMaxLength(4000);
        builder.Property(x => x.Type).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<NotificationType>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Channel).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<NotificationChannel>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.DeliveryStatus).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<NotificationDeliveryStatus>(t)).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.RecipientId, x.DeliveryStatus });
        builder.HasIndex(x => x.CreatedAt);
    }
}

public sealed class NotificationPreferenceConfiguration : IEntityTypeConfiguration<NotificationPreference>
{
    public void Configure(EntityTypeBuilder<NotificationPreference> builder)
    {
        builder.ToTable("notification_preferences", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Channel).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<NotificationChannel>(t)).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => new { x.UserId, x.Channel }).IsUnique();
    }
}
