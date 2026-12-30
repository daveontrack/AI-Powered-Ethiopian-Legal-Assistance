using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("appointments", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TimeZone).HasMaxLength(64).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(2000);
        builder.Property(x => x.CancellationReason).HasMaxLength(2000);
        builder.Property(x => x.Status).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<AppointmentStatus>(t)).HasMaxLength(32).IsRequired();
        builder.HasOne<AvailabilitySlot>().WithMany().HasForeignKey(x => x.AvailabilitySlotId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => new { x.LawyerId, x.StartAt });
        builder.HasIndex(x => x.ClientId);
        builder.HasIndex(x => x.Status);
    }
}

public sealed class AppointmentParticipantConfiguration : IEntityTypeConfiguration<AppointmentParticipant>
{
    public void Configure(EntityTypeBuilder<AppointmentParticipant> builder)
    {
        builder.ToTable("appointment_participants", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Role).HasMaxLength(32).IsRequired();
        builder.HasOne(x => x.Appointment).WithMany(x => x.Participants).HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("availability_slots", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.TimeZone).HasMaxLength(64).IsRequired();
        builder.HasIndex(x => new { x.LawyerId, x.StartAt });
    }
}
