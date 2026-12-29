using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.UnitTests.Domain;

public sealed class LegalCaseTests
{
    private readonly Guid ownerId = Guid.NewGuid();

    [Fact]
    public void Create_StartsOpenWithLegalAreas()
    {
        var legalCase = CreateCase(LegalArea.Civil, LegalArea.Tenancy);

        Assert.Equal(CaseStatus.Open, legalCase.Status);
        Assert.Null(legalCase.ArchivedAt);
        Assert.Equal([LegalArea.Civil, LegalArea.Tenancy], legalCase.LegalAreas.Select(area => area.LegalArea));
        Assert.Equal("Title", legalCase.Title);
        Assert.Equal("Client A", legalCase.ClientName.Value);
    }

    [Fact]
    public void Create_RequiresTitle()
    {
        Assert.Throws<DomainException>(() =>
            LegalCase.Create(ownerId, " ", PersonName.Create("Client A"), Jurisdiction.Federal, "Pleading", CaseSide.Plaintiff, [LegalArea.Civil]));
    }

    [Fact]
    public void Create_RequiresStage()
    {
        Assert.Throws<DomainException>(() =>
            LegalCase.Create(ownerId, "Title", PersonName.Create("Client A"), Jurisdiction.Federal, "", CaseSide.Plaintiff, [LegalArea.Civil]));
    }

    [Fact]
    public void Create_RequiresOwner()
    {
        Assert.Throws<DomainException>(() =>
            LegalCase.Create(Guid.Empty, "Title", PersonName.Create("Client A"), Jurisdiction.Federal, "Pleading", CaseSide.Plaintiff, [LegalArea.Civil]));
    }

    [Fact]
    public void Create_RequiresAtLeastOneLegalArea()
    {
        Assert.Throws<DomainException>(() =>
            LegalCase.Create(ownerId, "Title", PersonName.Create("Client A"), Jurisdiction.Federal, "Pleading", CaseSide.Plaintiff, []));
    }

    [Fact]
    public void Create_RemovesDuplicateLegalAreas()
    {
        var legalCase = CreateCase(LegalArea.Civil, LegalArea.Civil, LegalArea.Family);

        Assert.Equal(2, legalCase.LegalAreas.Count);
    }

    [Fact]
    public void ChangeStatus_Archived_SetsTimestamp()
    {
        var legalCase = CreateCase();
        var at = new DateTimeOffset(2026, 3, 1, 8, 0, 0, TimeSpan.Zero);

        legalCase.ChangeStatus(CaseStatus.Archived, at);

        Assert.Equal(CaseStatus.Archived, legalCase.Status);
        Assert.Equal(at, legalCase.ArchivedAt);
    }

    [Fact]
    public void ChangeStatus_Reopened_ClearsArchiveTimestamp()
    {
        var legalCase = CreateCase();
        legalCase.ChangeStatus(CaseStatus.Archived, DateTimeOffset.UtcNow);

        legalCase.ChangeStatus(CaseStatus.Open, DateTimeOffset.UtcNow);

        Assert.Equal(CaseStatus.Open, legalCase.Status);
        Assert.Null(legalCase.ArchivedAt);
    }

    [Fact]
    public void RemoveLegalArea_KeepsLastArea()
    {
        var legalCase = CreateCase();

        Assert.Throws<DomainException>(() => legalCase.RemoveLegalArea(LegalArea.Civil));
    }

    [Fact]
    public void AddLegalArea_IgnoresDuplicate()
    {
        var legalCase = CreateCase();

        legalCase.AddLegalArea(LegalArea.Civil);

        Assert.Single(legalCase.LegalAreas);
    }

    [Fact]
    public void UpdateDetails_TrimsValuesAndKeepsUntouchedFields()
    {
        var legalCase = CreateCase();
        legalCase.UpdateDetails(forum: "  Federal High Court ", caseNumber: " 123/2026 ");

        Assert.Equal("Federal High Court", legalCase.Forum);
        Assert.Equal("123/2026", legalCase.CaseNumber);
        Assert.Equal("Pleading", legalCase.Stage);
        Assert.Equal("Title", legalCase.Title);

        legalCase.UpdateDetails(description: "   ");

        Assert.Null(legalCase.Description);
    }

    private LegalCase CreateCase(params LegalArea[] areas)
    {
        var selected = areas.Length == 0 ? [LegalArea.Civil] : areas;

        return LegalCase.Create(
            ownerId,
            "Title",
            PersonName.Create("Client A"),
            Jurisdiction.Federal,
            "Pleading",
            CaseSide.Plaintiff,
            selected);
    }
}
