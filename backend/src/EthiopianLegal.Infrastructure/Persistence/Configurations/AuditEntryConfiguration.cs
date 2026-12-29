using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AuditEntry"/> to the <c>platform.audit_entries</c> table.
/// </summary>
public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("audit_entries");
        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Action).HasMaxLength(200).IsRequired();
        builder.Property(entry => entry.ResourceType).HasMaxLength(100);
        builder.Property(entry => entry.ResourceId).HasMaxLength(100);
        builder.Property(entry => entry.CorrelationId).HasMaxLength(100);
        builder.Property(entry => entry.IpAddress).HasMaxLength(64);
        builder.Property(entry => entry.Details).HasColumnType("jsonb");

        builder.HasIndex(entry => entry.CreatedAt);
        builder.HasIndex(entry => new { entry.ResourceType, entry.ResourceId });
        builder.HasIndex(entry => entry.ActorId);
    }
}
