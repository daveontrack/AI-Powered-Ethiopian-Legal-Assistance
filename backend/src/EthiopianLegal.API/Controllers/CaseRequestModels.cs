using EthiopianLegal.Domain.Enums;

namespace EthiopianLegal.API.Controllers;

/// <summary>Body of <c>POST /api/v1/cases</c>.</summary>
public sealed record CreateCaseRequest(
    string Title,
    string ClientName,
    string Stage,
    CaseSide Side,
    Jurisdiction Jurisdiction,
    LegalArea[] LegalAreas,
    string? OtherParties = null,
    string? Forum = null,
    string? CaseNumber = null,
    string? Description = null);

/// <summary>Body of <c>PUT /api/v1/cases/{id}</c>.</summary>
public sealed record UpdateCaseRequest(
    string? Title = null,
    string? Stage = null,
    CaseStatus? Status = null,
    string? OtherParties = null,
    string? Forum = null,
    string? CaseNumber = null,
    string? Description = null,
    LegalArea[]? LegalAreas = null);
