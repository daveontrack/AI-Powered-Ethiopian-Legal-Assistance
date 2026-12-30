using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class SystemConfigurationConfiguration : IEntityTypeConfiguration<SystemConfiguration>
{
    public void Configure(EntityTypeBuilder<SystemConfiguration> builder)
    {
        builder.ToTable("system_configurations", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Value).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.Category).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<ConfigCategory>(t)).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.Key).IsUnique();
        builder.HasIndex(x => x.Category);
    }
}

public sealed class ConfigurationChangeConfiguration : IEntityTypeConfiguration<ConfigurationChange>
{
    public void Configure(EntityTypeBuilder<ConfigurationChange> builder)
    {
        builder.ToTable("configuration_changes", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.NewValue).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.PreviousValue).HasMaxLength(4000);
        builder.HasOne(x => x.SystemConfiguration).WithMany(x => x.Changes).HasForeignKey(x => x.SystemConfigurationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => x.SystemConfigurationId);
    }
}
