using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class DraftDocumentConfiguration : IEntityTypeConfiguration<DraftDocument>
{
    public void Configure(EntityTypeBuilder<DraftDocument> builder)
    {
        builder.ToTable("draft_documents", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<DraftCategory>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<DraftStatus>(t)).HasMaxLength(32).IsRequired();
        builder.HasOne(x => x.CurrentVersion).WithMany().HasForeignKey(x => x.CurrentVersionId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.Status);
    }
}

public sealed class DraftVersionConfiguration : IEntityTypeConfiguration<DraftVersion>
{
    public void Configure(EntityTypeBuilder<DraftVersion> builder)
    {
        builder.ToTable("draft_versions", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Content).IsRequired();
        builder.Property(x => x.ChangeNote).HasMaxLength(2000);
        builder.HasOne(x => x.DraftDocument).WithMany(x => x.Versions).HasForeignKey(x => x.DraftDocumentId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.DraftDocumentId, x.VersionNumber }).IsUnique();
    }
}

public sealed class DraftTemplateConfiguration : IEntityTypeConfiguration<DraftTemplate>
{
    public void Configure(EntityTypeBuilder<DraftTemplate> builder)
    {
        builder.ToTable("draft_templates", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Content).IsRequired();
        builder.Property(x => x.LanguageCode).HasMaxLength(16).IsRequired();
        builder.Property(x => x.Category).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<DraftCategory>(t)).HasMaxLength(32).IsRequired();
    }
}
