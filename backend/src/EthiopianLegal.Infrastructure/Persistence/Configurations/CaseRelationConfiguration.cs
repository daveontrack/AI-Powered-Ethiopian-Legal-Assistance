using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CaseRelation"/> to <c>legal.case_relations</c>.
/// </summary>
public sealed class CaseRelationConfiguration : IEntityTypeConfiguration<CaseRelation>
{
    public void Configure(EntityTypeBuilder<CaseRelation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable(
            "case_relations",
            LegalAssistanceDbContext.BusinessSchema,
            table => table.HasCheckConstraint(
                "CK_case_relations_DistinctCases",
                "\"SourceCaseId\" <> \"TargetCaseId\""));

        builder.HasKey(relation => new { relation.SourceCaseId, relation.TargetCaseId });

        builder.HasOne(relation => relation.TargetCase)
            .WithMany()
            .HasForeignKey(relation => relation.TargetCaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(relation => relation.TargetCaseId);
    }
}
