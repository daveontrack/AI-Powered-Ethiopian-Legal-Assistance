using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

public sealed class ResearchProjectConfiguration : IEntityTypeConfiguration<ResearchProject>
{
    public void Configure(EntityTypeBuilder<ResearchProject> builder)
    {
        builder.ToTable("research_projects", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(4000);
        builder.Property(x => x.LegalDomain).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<LegalDomain>(t)).HasMaxLength(32).IsRequired();
        builder.Property(x => x.Status).HasConversion(v => EnumText.ToStorage(v), t => EnumText.Parse<ResearchStatus>(t)).HasMaxLength(32).IsRequired();
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.LegalDomain);
    }
}

public sealed class ResearchQueryConfiguration : IEntityTypeConfiguration<ResearchQuery>
{
    public void Configure(EntityTypeBuilder<ResearchQuery> builder)
    {
        builder.ToTable("research_queries", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.QueryText).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Filters).HasMaxLength(2000);
        builder.HasOne(x => x.ResearchProject).WithMany(x => x.Queries).HasForeignKey(x => x.ResearchProjectId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class ResearchSessionConfiguration : IEntityTypeConfiguration<ResearchSession>
{
    public void Configure(EntityTypeBuilder<ResearchSession> builder)
    {
        builder.ToTable("research_sessions", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.HasOne(x => x.ResearchProject).WithMany(x => x.Sessions).HasForeignKey(x => x.ResearchProjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => x.OwnerId);
        builder.HasIndex(x => x.StartedAt);
    }
}

public sealed class ResearchResultConfiguration : IEntityTypeConfiguration<ResearchResult>
{
    public void Configure(EntityTypeBuilder<ResearchResult> builder)
    {
        builder.ToTable("research_results", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Source).HasMaxLength(300);
        builder.Property(x => x.Citation).HasMaxLength(300);
        builder.Property(x => x.Snippet).HasMaxLength(4000);
        builder.HasOne(x => x.ResearchSession).WithMany(x => x.Results).HasForeignKey(x => x.ResearchSessionId).OnDelete(DeleteBehavior.Cascade);
    }
}

public sealed class SavedReferenceConfiguration : IEntityTypeConfiguration<SavedReference>
{
    public void Configure(EntityTypeBuilder<SavedReference> builder)
    {
        builder.ToTable("saved_references", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Citation).HasMaxLength(300);
        builder.Property(x => x.SourceUrl).HasMaxLength(1000);
        builder.Property(x => x.Notes).HasMaxLength(4000);
        builder.HasOne(x => x.ResearchProject).WithMany(x => x.SavedReferences).HasForeignKey(x => x.ResearchProjectId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(x => x.OwnerId);
    }
}
