using EthiopianLegal.Domain.Entities;
using EthiopianLegal.Domain.Enums;
using EthiopianLegal.Infrastructure.Persistence.Conversions;

namespace EthiopianLegal.API.Controllers;

/// <summary>API representation of a legal case.</summary>
public sealed record CaseResponse(
    Guid Id,
    string Title,
    string ClientName,
    string? OtherParties,
    CaseSide Side,
    Jurisdiction Jurisdiction,
    string? Forum,
    string? CaseNumber,
    string Stage,
    CaseStatus Status,
    string? Description,
    DateTimeOffset? ArchivedAt,
    LegalArea[] LegalAreas,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt)
{
    public static CaseResponse From(LegalCase legalCase) =>
        new(
            legalCase.Id,
            legalCase.Title,
            legalCase.ClientName.Value,
            legalCase.OtherParties,
            legalCase.Side,
            legalCase.Jurisdiction,
            legalCase.Forum,
            legalCase.CaseNumber,
            legalCase.Stage,
            legalCase.Status,
            legalCase.Description,
            legalCase.ArchivedAt,
            legalCase.LegalAreas.Select(area => area.LegalArea).ToArray(),
            legalCase.CreatedAt,
            legalCase.UpdatedAt);
}
