using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EthiopianLegal.UnitTests.Persistence;

public sealed class ModelConfigurationTests
{
    [Fact]
    public void AuditMapping_IsUnchangedByPhase02()
    {
        using var context = CreateContext();
        var audit = context.Model.FindEntityType(typeof(AuditEntry));

        Assert.NotNull(audit);
        Assert.Equal("audit_entries", audit.GetTableName());
        Assert.Equal(LegalAssistanceDbContext.Schema, audit.GetSchema());

        var expected = new[]
        {
            "Id", "Action", "ResourceType", "ResourceId", "ActorId",
            "CorrelationId", "IpAddress", "Details", "CreatedAt", "UpdatedAt",
        };

        Assert.Equal(
            expected.OrderBy(name => name, StringComparer.Ordinal),
            audit.GetProperties().Select(property => property.Name).OrderBy(name => name, StringComparer.Ordinal));
    }

    [Fact]
    public void AuditEntry_IsTheOnlyPlatformTable()
    {
        using var context = CreateContext();

        var platformTables = context.Model.GetEntityTypes()
            .Where(entity => entity.GetSchema() == LegalAssistanceDbContext.Schema)
            .Select(entity => entity.GetTableName())
            .Distinct();

        Assert.Equal(["audit_entries"], platformTables);
    }

    [Theory]
    [InlineData(typeof(UserProfile), "user_profiles")]
    [InlineData(typeof(LawyerLicenceApplication), "lawyer_licence_applications")]
    [InlineData(typeof(LegalCase), "cases")]
    [InlineData(typeof(CaseDocument), "case_documents")]
    [InlineData(typeof(CaseLegalArea), "case_legal_areas")]
    [InlineData(typeof(CaseRelation), "case_relations")]
    public void BusinessEntity_MapsToLegalSchema(Type entityType, string expectedTable)
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(entityType);

        Assert.NotNull(entity);
        Assert.Equal(expectedTable, entity.GetTableName());
        Assert.Equal(LegalAssistanceDbContext.BusinessSchema, entity.GetSchema());
    }

    [Fact]
    public void UserProfile_EmailIsUnique()
    {
        using var context = CreateContext();
        var profile = context.Model.FindEntityType(typeof(UserProfile))!;

        var emailIndex = profile.GetIndexes()
            .Single(index => index.Properties.Single().Name == nameof(UserProfile.Email));

        Assert.True(emailIndex.IsUnique);
    }

    [Fact]
    public void Case_CaseNumberIsUniquePerJurisdictionAndOptional()
    {
        using var context = CreateContext();
        var legalCase = context.Model.FindEntityType(typeof(LegalCase))!;

        var index = legalCase.GetIndexes()
            .Single(candidate => candidate.Properties.Any(property => property.Name == nameof(LegalCase.CaseNumber)));

        Assert.True(index.IsUnique);
        Assert.Equal("\"CaseNumber\" IS NOT NULL", index.GetFilter());
    }

    [Fact]
    public void CaseDocument_HasSizeCheckConstraint()
    {
        using var context = CreateContext();
        var document = DesignTimeModel(context).FindEntityType(typeof(CaseDocument))!;

        var check = document.GetCheckConstraints().Single(constraint => constraint.Name == "CK_case_documents_SizeBytes");

        Assert.Contains("26214400", check.Sql, StringComparison.Ordinal);
    }

    [Fact]
    public void CaseRelation_HasDistinctCasesCheckConstraint()
    {
        using var context = CreateContext();
        var relation = DesignTimeModel(context).FindEntityType(typeof(CaseRelation))!;

        Assert.Contains(relation.GetCheckConstraints(), constraint => constraint.Name == "CK_case_relations_DistinctCases");
    }

    [Fact]
    public void JoinEntities_UseCompositeKeys()
    {
        using var context = CreateContext();

        var legalArea = context.Model.FindEntityType(typeof(CaseLegalArea))!;
        Assert.Equal(
            ["CaseId", "LegalArea"],
            legalArea.FindPrimaryKey()!.Properties.Select(property => property.Name));

        var relation = context.Model.FindEntityType(typeof(CaseRelation))!;
        Assert.Equal(
            ["SourceCaseId", "TargetCaseId"],
            relation.FindPrimaryKey()!.Properties.Select(property => property.Name));
    }

    [Fact]
    public void DeleteBehaviours_AreExplicit()
    {
        using var context = CreateContext();

        var caseOwner = context.Model.FindEntityType(typeof(LegalCase))!
            .GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(UserProfile));
        Assert.Equal(DeleteBehavior.Restrict, caseOwner.DeleteBehavior);

        var documentCase = context.Model.FindEntityType(typeof(CaseDocument))!
            .GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(LegalCase));
        Assert.Equal(DeleteBehavior.Cascade, documentCase.DeleteBehavior);

        var documentUploader = context.Model.FindEntityType(typeof(CaseDocument))!
            .GetForeignKeys()
            .Single(key => key.PrincipalEntityType.ClrType == typeof(UserProfile));
        Assert.Equal(DeleteBehavior.SetNull, documentUploader.DeleteBehavior);
    }

    [Fact]
    public void EnumColumns_UseTextConverters()
    {
        using var context = CreateContext();
        var legalCase = context.Model.FindEntityType(typeof(LegalCase))!;

        var status = legalCase.FindProperty(nameof(LegalCase.Status))!;

        var converter = status.GetValueConverter();
        Assert.NotNull(converter);
        Assert.Equal(typeof(string), converter.ProviderClrType);
        Assert.Equal(32, status.GetMaxLength());
    }

    private static IModel DesignTimeModel(LegalAssistanceDbContext context) =>
        context.GetService<IDesignTimeModel>().Model;

    private static LegalAssistanceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<LegalAssistanceDbContext>()
            .UseNpgsql("Host=localhost;Port=5432;Database=model_only;Username=model;Password=model")
            .Options;

        return new LegalAssistanceDbContext(options);
    }
}
