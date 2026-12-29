using EthiopianLegal.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EthiopianLegal.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LegalArticle"/> to <c>legal.legal_articles</c>.
/// </summary>
public sealed class LegalArticleConfiguration : IEntityTypeConfiguration<LegalArticle>
{
    public void Configure(EntityTypeBuilder<LegalArticle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        builder.ToTable("legal_articles", LegalAssistanceDbContext.BusinessSchema);
        builder.HasKey(article => article.Id);

        builder.Property(article => article.ArticleNumber).HasMaxLength(50).IsRequired();
        builder.Property(article => article.Heading).HasMaxLength(300);
        builder.Property(article => article.Content).IsRequired();

        builder.HasIndex(article => new { article.VersionId, article.Sequence }).IsUnique();
        builder.HasIndex(article => new { article.VersionId, article.ArticleNumber }).IsUnique();
    }
}
