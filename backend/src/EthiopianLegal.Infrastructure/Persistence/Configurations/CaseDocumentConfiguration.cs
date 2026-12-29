using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CaseDocument"/> to <c>legal.case_documents</c>.
/// </summary>
public sealed class CaseDocumentConfiguration : IEntityTypeConfiguration<CaseDocument>
{
    public void Configure(EntityTypeBuilder<CaseDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable(
            "case_documents",
            LegalAssistanceDbContext.BusinessSchema,
            table => table.HasCheckConstraint(
                "CK_case_documents_SizeBytes",
                "\"SizeBytes\" > 0 AND \"SizeBytes\" <= 26214400"));

        builder.HasKey(document => document.Id);

        builder.Property(document => document.FileName).HasMaxLength(260).IsRequired();
        builder.Property(document => document.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(document => document.StorageKey).HasMaxLength(500).IsRequired();
        builder.Property(document => document.ChecksumSha256).HasMaxLength(64);
        builder.Property(document => document.FailureReason).HasMaxLength(500);

        builder.Property(document => document.Status)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<DocumentStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(document => new { document.CaseId, document.Status });
        builder.HasIndex(document => document.UploadedByProfileId);

        builder.HasOne<UserProfile>()
            .WithMany()
            .HasForeignKey(document => document.UploadedByProfileId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
