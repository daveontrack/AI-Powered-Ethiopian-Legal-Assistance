using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EthiopianLegal.UnitTests.Persistence;

public sealed class LibraryModelConfigurationTests
{
    [Theory]
    [InlineData(typeof(LegalSource), "legal_sources")]
    [InlineData(typeof(LegalSourceVersion), "legal_source_versions")]
    [InlineData(typeof(LegalArticle), "legal_articles")]
    public void LibraryEntity_MapsToLegalSchema(Type entityType, string expectedTable)
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(entityType);

        Assert.NotNull(entity);
        Assert.Equal(expectedTable, entity.GetTableName());
        Assert.Equal(LegalAssistanceDbContext.BusinessSchema, entity.GetSchema());
    }

    [Fact]
    public void LegalSource_ReferenceIsUniquePerJurisdictionAndType()
    {
        using var context = CreateContext();
        var source = context.Model.FindEntityType(typeof(LegalSource))!;

        var index = source.GetIndexes().Single(candidate =>
            candidate.Properties.Select(property => property.Name).SequenceEqual(["Jurisdiction", "SourceType", "ReferenceNumber"]));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Version_IsUniquePerSourceAndNumber()
    {
        using var context = CreateContext();
        var version = context.Model.FindEntityType(typeof(LegalSourceVersion))!;

        var index = version.GetIndexes().Single(candidate =>
            candidate.Properties.Select(property => property.Name).SequenceEqual(["SourceId", "VersionNumber"]));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Article_SequenceAndNumberAreUniquePerVersion()
    {
        using var context = CreateContext();
        var article = context.Model.FindEntityType(typeof(LegalArticle))!;

        var uniqueIndexes = article.GetIndexes().Where(index => index.IsUnique).ToList();

        Assert.Contains(uniqueIndexes, index =>
            index.Properties.Select(property => property.Name).SequenceEqual(["VersionId", "Sequence"]));
        Assert.Contains(uniqueIndexes, index =>
            index.Properties.Select(property => property.Name).SequenceEqual(["VersionId", "ArticleNumber"]));
    }

    [Fact]
    public void DeleteBehaviours_AreExplicit()
    {
        using var context = CreateContext();

        var versionSource = context.Model.FindEntityType(typeof(LegalSourceVersion))!
            .GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(LegalSource));
        Assert.Equal(DeleteBehavior.Cascade, versionSource.DeleteBehavior);

        var articleVersion = context.Model.FindEntityType(typeof(LegalArticle))!
            .GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(LegalSourceVersion));
        Assert.Equal(DeleteBehavior.Cascade, articleVersion.DeleteBehavior);

        var sourceProfiles = context.Model.FindEntityType(typeof(LegalSource))!
            .GetForeignKeys()
            .Where(key => key.PrincipalEntityType.ClrType == typeof(UserProfile))
            .ToList();
        Assert.Equal(2, sourceProfiles.Count);
        Assert.All(sourceProfiles, key => Assert.Equal(DeleteBehavior.SetNull, key.DeleteBehavior));
    }

    [Fact]
    public void EnumColumns_UseTextConverters()
    {
        using var context = CreateContext();
        var source = context.Model.FindEntityType(typeof(LegalSource))!;

        foreach (var name in new[] { "Jurisdiction", "SourceType", "Status", "IndexStatus" })
        {
            var property = source.FindProperty(name)!;
            Assert.NotNull(property.GetValueConverter());
            Assert.Equal(typeof(string), property.GetValueConverter()!.ProviderClrType);
        }
    }

    private static LegalAssistanceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LegalAssistanceDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=model_only;Username=model;Password=model")
            .Options;

        return new LegalAssistanceDbContext(options);
    }
}
