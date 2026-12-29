using EthiopianLegal.Domain.Common;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Domain.ValueObjects;

namespace EthiopianLegal.Domain.Entities;

/// <summary>
/// A legal case managed by a lawyer. The case holds the client details, the forum and
/// its legal areas. Documents and related cases are loaded through separate queries.
/// </summary>
public sealed class LegalCase : Entity
{
    private LegalCase()
    {
    }

    private LegalCase(
        Guid ownerProfileId,
        string title,
        PersonName clientName,
        Jurisdiction jurisdiction,
        string stage,
        CaseSide side,
        IEnumerable<LegalArea> legalAreas)
    {
        OwnerProfileId = ownerProfileId;
        Title = title;
        ClientName = clientName;
        Jurisdiction = jurisdiction;
        Stage = stage;
        Side = side;
        Status = CaseStatus.Open;
        LegalAreas = legalAreas
            .Distinct()
            .Select(area => new CaseLegalArea { LegalArea = area })
            .ToList();
    }

    /// <summary>Gets the profile of the lawyer who owns the case.</summary>
    public Guid OwnerProfileId { get; private set; }

    /// <summary>Gets the owning profile.</summary>
    public UserProfile? Owner { get; private set; }

    /// <summary>Gets the case title.</summary>
    public string Title { get; private set; } = string.Empty;

    /// <summary>Gets the client name.</summary>
    public PersonName ClientName { get; private set; } = null!;

    /// <summary>Gets the other parties as free text.</summary>
    public string? OtherParties { get; private set; }

    /// <summary>Gets the client side.</summary>
    public CaseSide Side { get; private set; }

    /// <summary>Gets the jurisdiction.</summary>
    public Jurisdiction Jurisdiction { get; private set; }

    /// <summary>Gets the court or forum name.</summary>
    public string? Forum { get; private set; }

    /// <summary>Gets the official case number. Unique per jurisdiction.</summary>
    public string? CaseNumber { get; private set; }

    /// <summary>Gets the procedural stage, for example Pleading or Evidence.</summary>
    public string Stage { get; private set; } = string.Empty;

    /// <summary>Gets the case status.</summary>
    public CaseStatus Status { get; private set; }

    /// <summary>Gets the case description.</summary>
    public string? Description { get; private set; }

    /// <summary>Gets when the case was archived.</summary>
    public DateTimeOffset? ArchivedAt { get; private set; }

    /// <summary>Gets the legal areas of the case.</summary>
    public List<CaseLegalArea> LegalAreas { get; private set; } = [];

    /// <summary>Gets the documents of the case.</summary>
    public List<CaseDocument> Documents { get; private set; } = [];

    /// <summary>Gets the relations from this case to other cases.</summary>
    public List<CaseRelation> RelatedCases { get; private set; } = [];

    /// <summary>Creates an open case with at least one legal area.</summary>
    public static LegalCase Create(
        Guid ownerProfileId,
        string title,
        PersonName clientName,
        Jurisdiction jurisdiction,
        string stage,
        CaseSide side,
        IEnumerable<LegalArea> legalAreas)
    {
        ArgumentNullException.ThrowIfNull(clientName);
        ArgumentNullException.ThrowIfNull(legalAreas);

        if (ownerProfileId == Guid.Empty)
        {
            throw new DomainException("A case needs an owner.");
        }

        var trimmedTitle = RequireText(title, 200, "A case title is required.");
        var trimmedStage = RequireText(stage, 100, "A case stage is required.");

        var areas = legalAreas.Distinct().ToList();
        if (areas.Count == 0)
        {
            throw new DomainException("A case needs at least one legal area.");
        }

        return new LegalCase(ownerProfileId, trimmedTitle, clientName, jurisdiction, trimmedStage, side, areas);
    }

    /// <summary>Changes the case details. A null value leaves the current value in place.</summary>
    public void UpdateDetails(
        string? title = null,
        string? otherParties = null,
        string? forum = null,
        string? caseNumber = null,
        string? stage = null,
        string? description = null)
    {
        if (title is not null)
        {
            Title = RequireText(title, 200, "A case title is required.");
        }

        if (stage is not null)
        {
            Stage = RequireText(stage, 100, "A case stage is required.");
        }

        OtherParties = OptionalText(otherParties, 500, OtherParties);
        Forum = OptionalText(forum, 200, Forum);
        CaseNumber = OptionalText(caseNumber, 100, CaseNumber);
        Description = OptionalText(description, 4000, Description);
    }

    /// <summary>Changes the case status. Archived cases get an archive timestamp.</summary>
    public void ChangeStatus(CaseStatus status, DateTimeOffset at)
    {
        Status = status;
        ArchivedAt = status == CaseStatus.Archived ? at : null;
    }

    /// <summary>Adds a legal area. Duplicates are ignored.</summary>
    public void AddLegalArea(LegalArea area)
    {
        if (LegalAreas.Any(item => item.LegalArea == area))
        {
            return;
        }

        LegalAreas.Add(new CaseLegalArea { LegalArea = area });
    }

    /// <summary>Removes a legal area. A case keeps at least one legal area.</summary>
    public void RemoveLegalArea(LegalArea area)
    {
        if (LegalAreas.Count <= 1)
        {
            throw new DomainException("A case needs at least one legal area.");
        }

        LegalAreas.RemoveAll(item => item.LegalArea == area);
    }

    private static string RequireText(string? value, int maxLength, string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException(message);
        }

        return OptionalText(value, maxLength, null)!;
    }

    private static string? OptionalText(string? value, int maxLength, string? current)
    {
        if (value is null)
        {
            return current;
        }

        var trimmed = value.Trim();
        if (trimmed.Length == 0)
        {
            return null;
        }

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"The value cannot be longer than {maxLength} characters.");
        }

        return trimmed;
    }
}
