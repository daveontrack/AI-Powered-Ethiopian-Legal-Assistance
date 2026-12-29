using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalSource"/> to <c>legal.legal_sources</c>.
/// </summary>
public sealed class LegalSourceConfiguration : IEntityTypeConfiguration<LegalSource>
{
    public void Configure(EntityTypeBuilder<LegalSource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("legal_sources", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(source => source.Id);

        builder.Property(source => source.Title).HasMaxLength(300).IsRequired();
        builder.Property(source => source.ReferenceNumber).HasMaxLength(100).IsRequired();
        builder.Property(source => source.IssuingBody).HasMaxLength(200).IsRequired();
        builder.Property(source => source.LanguageCode).HasMaxLength(8).IsRequired();
        builder.Property(source => source.Summary).HasMaxLength(4000);
        builder.Property(source => source.IndexNote).HasMaxLength(500);
        builder.Property(source => source.PublicationDate).HasColumnType("date");
        builder.Property(source => source.EffectiveDate).HasColumnType("date");

        builder.Property(source => source.Jurisdiction)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<Jurisdiction>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(source => source.SourceType)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<LegalSourceType>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(source => source.Status)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<LegalSourceStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(source => source.IndexStatus)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<LegalIndexStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(source => new { source.Jurisdiction, source.SourceType, source.ReferenceNumber }).IsUnique();
        builder.HasIndex(source => new { source.Status, source.Jurisdiction });
        builder.HasIndex(source => source.IndexStatus);

        builder.HasMany(source => source.Versions)
            .WithOne(version => version.Source)
            .HasForeignKey(version => version.SourceId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(source => source.VerifiedByProfileId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(source => source.PublishedByProfileId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
