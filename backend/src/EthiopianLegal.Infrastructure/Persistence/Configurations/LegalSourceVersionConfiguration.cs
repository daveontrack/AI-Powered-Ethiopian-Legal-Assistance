using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalSourceVersion"/> to <c>legal.legal_source_versions</c>.
/// </summary>
public sealed class LegalSourceVersionConfiguration : IEntityTypeConfiguration<LegalSourceVersion>
{
    public void Configure(EntityTypeBuilder<LegalSourceVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("legal_source_versions", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(version => version.Id);

        builder.Property(version => version.ChangeNote).HasMaxLength(1000);
        builder.Property(version => version.EffectiveFrom).HasColumnType("date");

        builder.HasIndex(version => new { version.SourceId, version.VersionNumber }).IsUnique();

        builder.HasMany(version => version.Articles)
            .WithOne(article => article.Version)
            .HasForeignKey(article => article.VersionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
