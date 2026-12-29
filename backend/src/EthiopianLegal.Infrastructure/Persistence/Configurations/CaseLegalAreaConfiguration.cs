using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CaseLegalArea"/> to <c>legal.case_legal_areas</c>.
/// </summary>
public sealed class CaseLegalAreaConfiguration : IEntityTypeConfiguration<CaseLegalArea>
{
    public void Configure(EntityTypeBuilder<CaseLegalArea> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("case_legal_areas", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(area => new { area.CaseId, area.LegalArea });

        builder.Property(area => area.LegalArea)
            .HasConversion(value => EnumText.ToStorage(value), text => EnumText.Parse<LegalArea>(text))
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(area => area.LegalArea);
    }
}
