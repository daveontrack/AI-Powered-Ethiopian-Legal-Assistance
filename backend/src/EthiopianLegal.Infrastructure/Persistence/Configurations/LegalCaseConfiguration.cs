using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalCase"/> to <c>legal.cases</c>.
/// </summary>
public sealed class LegalCaseConfiguration : IEntityTypeConfiguration<LegalCase>
{
    public void Configure(EntityTypeBuilder<LegalCase> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("cases", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(legalCase => legalCase.Id);

        builder.Property(legalCase => legalCase.Title).HasMaxLength(200).IsRequired();

        builder.Property(legalCase => legalCase.ClientName)
            .HasConversion(name => name.Value, value => PersonName.Create(value))
            .HasMaxLength(PersonName.MaxLength)
            .IsRequired();

        builder.Property(legalCase => legalCase.OtherParties).HasMaxLength(500);
        builder.Property(legalCase => legalCase.Forum).HasMaxLength(200);
        builder.Property(legalCase => legalCase.CaseNumber).HasMaxLength(100);
        builder.Property(legalCase => legalCase.Stage).HasMaxLength(100).IsRequired();
        builder.Property(legalCase => legalCase.Description).HasMaxLength(4000);

        builder.Property(legalCase => legalCase.Side)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<CaseSide>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(legalCase => legalCase.Jurisdiction)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<Jurisdiction>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(legalCase => legalCase.Status)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<CaseStatus>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(legalCase => new { legalCase.OwnerProfileId, legalCase.Status });
        builder.HasIndex(legalCase => new { legalCase.Status, legalCase.UpdatedAt });
        builder.HasIndex(legalCase => new { legalCase.Jurisdiction, legalCase.CaseNumber })
            .IsUnique()
            .HasFilter("\"CaseNumber\" IS NOT NULL");

        builder.HasMany(legalCase => legalCase.LegalAreas)
            .WithOne(area => area.Case)
            .HasForeignKey(area => area.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(legalCase => legalCase.Documents)
            .WithOne(document => document.Case)
            .HasForeignKey(document => document.CaseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(legalCase => legalCase.RelatedCases)
            .WithOne(relation => relation.SourceCase)
            .HasForeignKey(relation => relation.SourceCaseId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
