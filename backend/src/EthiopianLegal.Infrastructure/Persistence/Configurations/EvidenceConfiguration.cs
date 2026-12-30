using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class EvidenceRecordConfiguration : IEntityTypeConfiguration<EvidenceRecord>
{
    public void Configure(EntityTypeBuilder<EvidenceRecord> builder)
    {
        builder.ToTable("evidence_records", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.EvidenceType).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<EvidenceType>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<EvidenceStatus>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.AccessLevel).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<EvidenceAccessLevel>(t)).HasMaxLength(32).IsRequired();
        builder.HasOne(x => x.Case).WithMany().HasForeignKey(x => x.CaseId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.CaseId);
        builder.HasIndex(x => x.Status);
    }
}

public sealed class EvidenceFileConfiguration : IEntityTypeConfiguration<EvidenceFile>
{
    public void Configure(EntityTypeBuilder<EvidenceFile> builder)
    {
        builder.ToTable("evidence_files", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FileName).HasMaxLength(260).IsRequired();
        builder.Property(x => x.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(x => x.StorageKey).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ChecksumSha256).HasMaxLength(64).IsRequired();
        builder.HasOne(x => x.EvidenceRecord).WithMany(x => x.Files).HasForeignKey(x => x.EvidenceRecordId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.EvidenceRecordId, x.StorageKey }).IsUnique();
    }
}

public sealed class EvidenceMetadataConfiguration : IEntityTypeConfiguration<EvidenceMetadata>
{
    public void Configure(EntityTypeBuilder<EvidenceMetadata> builder)
    {
        builder.ToTable("evidence_metadata", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Key).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Value).HasMaxLength(4000).IsRequired();
        builder.HasOne(x => x.EvidenceRecord).WithMany(x => x.Metadata).HasForeignKey(x => x.EvidenceRecordId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class EvidencePermissionConfiguration : IEntityTypeConfiguration<EvidencePermission>
{
    public void Configure(EntityTypeBuilder<EvidencePermission> builder)
    {
        builder.ToTable("evidence_permissions", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AccessLevel).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<EvidenceAccessLevel>(t)).HasMaxLength(32).IsRequired();
        builder.HasOne(x => x.EvidenceRecord).WithMany(x => x.Permissions).HasForeignKey(x => x.EvidenceRecordId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.EvidenceRecordId, x.GrantedToUserId });
    }
}

public sealed class EvidenceChainOfCustodyConfiguration : IEntityTypeConfiguration<EvidenceChainOfCustody>
{
    public void Configure(EntityTypeBuilder<EvidenceChainOfCustody> builder)
    {
        builder.ToTable("evidence_chain_of_custody", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.HasOne(x => x.EvidenceRecord).WithMany(x => x.ChainOfCustody).HasForeignKey(x => x.EvidenceRecordId).OnDelete(DeleteBehavior.Restrict);
    }
}

public sealed class EvidenceActivityConfiguration : IEntityTypeConfiguration<EvidenceActivity>
{
    public void Configure(EntityTypeBuilder<EvidenceActivity> builder)
    {
        builder.ToTable("evidence_activities", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Action).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Details).HasMaxLength(4000);
        builder.HasOne(x => x.EvidenceRecord).WithMany(x => x.Activities).HasForeignKey(x => x.EvidenceRecordId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => x.EvidenceRecordId);
    }
}
